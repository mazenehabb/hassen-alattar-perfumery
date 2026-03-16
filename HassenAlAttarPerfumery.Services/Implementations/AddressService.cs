using AutoMapper;
using HassenAlAttarPerfumery.Core.Entities;
using HassenAlAttarPerfumery.Repository.Interfaces;
using HassenAlAttarPerfumery.Services.Interfaces;
using HassenAlAttarPerfumery.Shared.OrderDtos;
using Microsoft.Extensions.Logging;

namespace HassenAlAttarPerfumery.Services.Implementations
{
    public class AddressService : IAddressService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<AddressService> _logger;

        public AddressService(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            ILogger<AddressService> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<IReadOnlyList<AddressDto>> GetUserAddressesAsync(int userId)
        {
            var addresses = await _unitOfWork.Repository<Address>()
                .FindAsync(a => a.UserId == userId && !a.IsDeleted);

            return _mapper.Map<IReadOnlyList<AddressDto>>(addresses);
        }

        public async Task<AddressDto?> GetAddressByIdAsync(int addressId, int userId, bool isAdmin)
        {
            var address = await _unitOfWork.Repository<Address>().GetByIdAsync(addressId);

            if (address == null || address.IsDeleted)
                return null;

            if (!isAdmin && address.UserId != userId)
                return null;

            return _mapper.Map<AddressDto>(address);
        }

        public async Task<AddressDto?> CreateAddressAsync(int userId, CreateAddressDto createAddressDto)
        {
            try
            {
                // لو المستخدم مختار ده كعنوان افتراضي، شيل الافتراضي من العناوين التانية
                if (createAddressDto.IsDefault)
                {
                    var existingDefault = await _unitOfWork.Repository<Address>()
                        .FindAsync(a => a.UserId == userId && a.IsDefault && !a.IsDeleted);

                    foreach (var addr in existingDefault)
                    {
                        addr.IsDefault = false;
                        _unitOfWork.Repository<Address>().Update(addr);
                    }
                }

                var address = new Address
                {
                    FullName = createAddressDto.FullName,
                    PhoneNumber = createAddressDto.PhoneNumber,
                    Street = createAddressDto.Street,
                    City = createAddressDto.City,
                    State = createAddressDto.State,
                    Country = createAddressDto.Country,
                    PostalCode = createAddressDto.PostalCode,
                    IsDefault = createAddressDto.IsDefault,
                    UserId = userId
                };

                await _unitOfWork.Repository<Address>().AddAsync(address);
                await _unitOfWork.CompleteAsync();

                _logger.LogInformation("تم إضافة عنوان جديد للمستخدم {UserId}", userId);

                return _mapper.Map<AddressDto>(address);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "خطأ في إضافة العنوان");
                throw;
            }
        }

        public async Task<AddressDto?> UpdateAddressAsync(int userId, UpdateAddressDto updateAddressDto)
        {
            try
            {
                var address = await _unitOfWork.Repository<Address>()
                    .GetByIdAsync(updateAddressDto.Id);

                if (address == null || address.UserId != userId || address.IsDeleted)
                    return null;

                // لو المستخدم مختار ده كعنوان افتراضي، شيل الافتراضي من العناوين التانية
                if (updateAddressDto.IsDefault && !address.IsDefault)
                {
                    var existingDefault = await _unitOfWork.Repository<Address>()
                        .FindAsync(a => a.UserId == userId && a.IsDefault && !a.IsDeleted);

                    foreach (var addr in existingDefault)
                    {
                        addr.IsDefault = false;
                        _unitOfWork.Repository<Address>().Update(addr);
                    }
                }

                // تحديث البيانات
                address.FullName = updateAddressDto.FullName;
                address.PhoneNumber = updateAddressDto.PhoneNumber;
                address.Street = updateAddressDto.Street;
                address.City = updateAddressDto.City;
                address.State = updateAddressDto.State;
                address.Country = updateAddressDto.Country;
                address.PostalCode = updateAddressDto.PostalCode;
                address.IsDefault = updateAddressDto.IsDefault;
                address.UpdatedAt = DateTime.UtcNow;

                _unitOfWork.Repository<Address>().Update(address);
                await _unitOfWork.CompleteAsync();

                _logger.LogInformation("تم تحديث العنوان {AddressId}", address.Id);

                return _mapper.Map<AddressDto>(address);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "خطأ في تحديث العنوان");
                throw;
            }
        }

        public async Task<bool> DeleteAddressAsync(int addressId, int userId, bool isAdmin)
        {
            try
            {
                var address = await _unitOfWork.Repository<Address>().GetByIdAsync(addressId);

                if (address == null || address.IsDeleted)
                    return false;

                if (!isAdmin && address.UserId != userId)
                    return false;

                address.IsDeleted = true;
                address.UpdatedAt = DateTime.UtcNow;

                _unitOfWork.Repository<Address>().Update(address);
                await _unitOfWork.CompleteAsync();

                _logger.LogInformation("تم حذف العنوان {AddressId}", addressId);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "خطأ في حذف العنوان");
                return false;
            }
        }

        public async Task<AddressDto?> SetDefaultAddressAsync(int addressId, int userId)
        {
            try
            {
                var address = await _unitOfWork.Repository<Address>().GetByIdAsync(addressId);

                if (address == null || address.UserId != userId || address.IsDeleted)
                    return null;

                // شيل الافتراضي من كل العناوين التانية
                var existingDefault = await _unitOfWork.Repository<Address>()
                    .FindAsync(a => a.UserId == userId && a.IsDefault && !a.IsDeleted);

                foreach (var addr in existingDefault)
                {
                    addr.IsDefault = false;
                    _unitOfWork.Repository<Address>().Update(addr);
                }

                // خلي ده العنوان الافتراضي
                address.IsDefault = true;
                address.UpdatedAt = DateTime.UtcNow;

                _unitOfWork.Repository<Address>().Update(address);
                await _unitOfWork.CompleteAsync();

                return _mapper.Map<AddressDto>(address);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "خطأ في تعيين العنوان الافتراضي");
                return null;
            }
        }
    }
}