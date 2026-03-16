using AutoMapper;
using HassenAlAttarPerfumery.Core.Entities;
using HassenAlAttarPerfumery.Repository.Interfaces;
using HassenAlAttarPerfumery.Shared.ProductDtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HassenAlAttarPerfumery.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]  // كل APIs محتاجة تسجيل دخول (ما عدا اللي عليها AllowAnonymous)
    public class ProductsController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public ProductsController(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        [HttpGet]
        [AllowAnonymous]  // أي حد يقدر يشوف المنتجات (حتى من غير تسجيل)
        public async Task<IActionResult> GetAll()
        {
            var products = await _unitOfWork.Products.GetAllProductsWithDetailsAsync();
            var productsDto = _mapper.Map<IReadOnlyList<ProductDto>>(products);
            return Ok(productsDto);
        }

        [HttpGet("{id}")]
        [AllowAnonymous]  // أي حد يقدر يشوف تفاصيل المنتج
        public async Task<IActionResult> GetById(int id)
        {
            var product = await _unitOfWork.Products.GetProductWithDetailsAsync(id);
            if (product == null)
                return NotFound();

            var productDto = _mapper.Map<ProductDto>(product);
            return Ok(productDto);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]  // الأدمن بس اللي يقدر يضيف منتج
        public async Task<IActionResult> Create(CreateProductDto createProductDto)
        {
            try
            {
                var product = _mapper.Map<Product>(createProductDto);

                await _unitOfWork.Repository<Product>().AddAsync(product);
                await _unitOfWork.CompleteAsync();

                var productDto = _mapper.Map<ProductDto>(product);
                return Ok(productDto);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]  // الأدمن بس اللي يقدر يعدل منتج
        public async Task<IActionResult> Update(int id, UpdateProductDto updateProductDto)
        {
            if (id != updateProductDto.Id)
                return BadRequest("ID mismatch");

            var existingProduct = await _unitOfWork.Repository<Product>().GetByIdAsync(id);
            if (existingProduct == null)
                return NotFound();

            _mapper.Map(updateProductDto, existingProduct);
            _unitOfWork.Repository<Product>().Update(existingProduct);
            await _unitOfWork.CompleteAsync();

            var productDto = _mapper.Map<ProductDto>(existingProduct);
            return Ok(productDto);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]  // الأدمن بس اللي يقدر يمسح منتج
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _unitOfWork.Repository<Product>().GetByIdAsync(id);
            if (product == null)
                return NotFound();

            _unitOfWork.Repository<Product>().Delete(product);
            await _unitOfWork.CompleteAsync();

            return Ok(new { message = "Product deleted successfully" });
        }

        [HttpGet("paged")]
        [AllowAnonymous]  // أي حد يقدر يشوف المنتجات مقسمة
        public async Task<IActionResult> GetPaged([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            var products = await _unitOfWork.Repository<Product>().GetPagedAsync(page, pageSize);
            var totalCount = await _unitOfWork.Repository<Product>().CountAsync();
            var productsDto = _mapper.Map<IReadOnlyList<ProductDto>>(products);

            return Ok(new
            {
                Data = productsDto,
                Page = page,
                PageSize = pageSize,
                TotalCount = totalCount,
                TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize)
            });
        }
    }
}