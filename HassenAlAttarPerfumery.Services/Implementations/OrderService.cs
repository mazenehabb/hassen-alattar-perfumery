using AutoMapper;
using HassenAlAttarPerfumery.Core.Entities;
using HassenAlAttarPerfumery.Core.Enums;
using HassenAlAttarPerfumery.Repository.Interfaces;
using HassenAlAttarPerfumery.Services.Interfaces;
using HassenAlAttarPerfumery.Shared.OrderDtos;
using Microsoft.Extensions.Logging;

namespace HassenAlAttarPerfumery.Services.Implementations
{
    public class OrderService : IOrderService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<OrderService> _logger;

        public OrderService(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            ILogger<OrderService> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        // 1. الحصول على طلب محدد (مع التحقق من الصلاحية)
        public async Task<OrderDto?> GetOrderByIdAsync(int orderId, int userId, bool isAdmin)
        {
            var order = await _unitOfWork.Orders.GetOrderWithDetailsAsync(orderId);

            if (order == null)
                return null;

            // التحقق من الصلاحية: المستخدم العادي يشوف طلباته فقط
            if (!isAdmin && order.UserId != userId)
                return null;

            return _mapper.Map<OrderDto>(order);
        }

        // 2. الحصول على طلبات المستخدم الحالي
        public async Task<IReadOnlyList<OrderDto>> GetUserOrdersAsync(int userId)
        {
            var orders = await _unitOfWork.Orders.GetUserOrdersAsync(userId);
            return _mapper.Map<IReadOnlyList<OrderDto>>(orders);
        }

        // 3. إنشاء طلب جديد
        public async Task<OrderDto?> CreateOrderAsync(int userId, CreateOrderDto createOrderDto)
        {
            try
            {
                // بدء transaction
                await _unitOfWork.BeginTransactionAsync();

                // التحقق من العنوان
                var address = await _unitOfWork.Repository<Address>()
                    .GetByIdAsync(createOrderDto.AddressId);

                if (address == null || address.UserId != userId)
                {
                    _logger.LogWarning("عنوان غير صالح للمستخدم {UserId}", userId);
                    await _unitOfWork.RollbackTransactionAsync();
                    return null;
                }

                // إنشاء رقم الطلب
                var orderNumber = GenerateOrderNumber();

                // حساب المجموع وإنشاء عناصر الطلب
                decimal subTotal = 0;
                var orderItems = new List<OrderItem>();

                foreach (var item in createOrderDto.OrderItems)
                {
                    var product = await _unitOfWork.Products.GetByIdAsync(item.ProductId);

                    if (product == null || product.StockQuantity < item.Quantity)
                    {
                        _logger.LogWarning("منتج غير متوفر: {ProductId}", item.ProductId);
                        await _unitOfWork.RollbackTransactionAsync();
                        throw new Exception($"المنتج {product?.Name} غير متوفر بالكمية المطلوبة");
                    }

                    // تحديث المخزون
                    product.StockQuantity -= item.Quantity;
                    _unitOfWork.Products.Update(product);

                    // إنشاء عنصر الطلب
                    var orderItem = new OrderItem
                    {
                        ProductId = product.Id,
                        ProductName = product.Name,
                        UnitPrice = product.DiscountPrice ?? product.Price,
                        Quantity = item.Quantity
                    };

                    orderItems.Add(orderItem);
                    subTotal += orderItem.TotalPrice;
                }

                // حساب الضرائب والشحن
                decimal taxAmount = subTotal * 0.14m; // 14% ضريبة
                decimal shippingCost = 50; // شحن ثابت

                // إنشاء الطلب
                var order = new Order
                {
                    OrderNumber = orderNumber,
                    UserId = userId,
                    AddressId = address.Id,
                    ShippingAddress = address,
                    Status = OrderStatus.Pending,
                    SubTotal = subTotal,
                    TaxAmount = taxAmount,
                    ShippingCost = shippingCost,
                    DiscountAmount = 0,
                    TotalAmount = subTotal + taxAmount + shippingCost,
                    Notes = createOrderDto.Notes,
                    OrderItems = orderItems,
                    ExpectedDeliveryDate = DateTime.UtcNow.AddDays(5)
                };

                await _unitOfWork.Orders.AddAsync(order);
                await _unitOfWork.CompleteAsync();
                await _unitOfWork.CommitTransactionAsync();

                _logger.LogInformation("تم إنشاء طلب جديد: {OrderNumber}", orderNumber);

                return await GetOrderByIdAsync(order.Id, userId, false);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "خطأ في إنشاء الطلب");
                await _unitOfWork.RollbackTransactionAsync();
                throw;
            }
        }

        // 4. إلغاء الطلب
        public async Task<bool> CancelOrderAsync(int orderId, int userId, bool isAdmin)
        {
            var order = await _unitOfWork.Orders.GetOrderWithDetailsAsync(orderId);

            if (order == null)
                return false;

            // التحقق من الصلاحية
            if (!isAdmin && order.UserId != userId)
                return false;

            // التحقق من إمكانية الإلغاء
            if (order.Status != OrderStatus.Pending && order.Status != OrderStatus.Processing)
                return false;

            // إعادة المخزون
            foreach (var item in order.OrderItems)
            {
                var product = await _unitOfWork.Products.GetByIdAsync(item.ProductId);
                if (product != null)
                {
                    product.StockQuantity += item.Quantity;
                    _unitOfWork.Products.Update(product);
                }
            }

            // تحديث حالة الطلب
            order.Status = OrderStatus.Cancelled;
            order.UpdatedAt = DateTime.UtcNow;

            _unitOfWork.Orders.Update(order);
            await _unitOfWork.CompleteAsync();

            _logger.LogInformation("تم إلغاء الطلب: {OrderNumber}", order.OrderNumber);
            return true;
        }

        // 5. تتبع الطلب (بدون تسجيل)
        public async Task<OrderDto?> TrackOrderAsync(string orderNumber)
        {
            var orders = await _unitOfWork.Orders.FindAsync(o => o.OrderNumber == orderNumber);
            var order = orders.FirstOrDefault();

            if (order == null)
                return null;

            // نجيب تفاصيل الطلب بدون معلومات حساسة
            var orderDto = _mapper.Map<OrderDto>(order);
            return orderDto;
        }

        // 6. كل الطلبات (للمشرف)
        public async Task<IReadOnlyList<OrderDto>> GetAllOrdersAsync()
        {
            var orders = await _unitOfWork.Orders.GetAllOrdersWithDetailsAsync();
            return _mapper.Map<IReadOnlyList<OrderDto>>(orders);
        }

        // 7. طلبات بحالة معينة (للمشرف)
        public async Task<IReadOnlyList<OrderDto>> GetOrdersByStatusAsync(string status)
        {
            var orders = await _unitOfWork.Orders.GetOrdersByStatusAsync(status);
            return _mapper.Map<IReadOnlyList<OrderDto>>(orders);
        }

        // 8. آخر الطلبات (للمشرف)
        public async Task<IReadOnlyList<OrderDto>> GetRecentOrdersAsync(int count)
        {
            var orders = await _unitOfWork.Orders.GetRecentOrdersAsync(count);
            return _mapper.Map<IReadOnlyList<OrderDto>>(orders);
        }

        // 9. تحديث حالة الطلب (للمشرف)
        public async Task<OrderDto?> UpdateOrderStatusAsync(int orderId, string status, DateTime? expectedDate = null)
        {
            var success = await _unitOfWork.Orders.UpdateOrderStatusAsync(orderId, status, expectedDate);

            if (!success)
                return null;

            return await GetOrderByIdAsync(orderId, 0, true);
        }

        // دالة مساعدة لتوليد رقم الطلب
        private string GenerateOrderNumber()
        {
            return $"ORD-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid():N}".Substring(0, 20).ToUpper();
        }
    }
}