using AutoMapper;
using HassenAlAttarPerfumery.Core.Entities;
using HassenAlAttarPerfumery.Repository.Interfaces;
using HassenAlAttarPerfumery.Shared.CategoryDtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HassenAlAttarPerfumery.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoriesController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public CategoriesController(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        // GET: api/Categories
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            // استخدام الطريقة الجديدة - تجيب النشطة فقط
            var categories = await _unitOfWork.Repository<Category>()
                .GetAllActiveAsync(c => c.SubCategories, c => c.ParentCategory);

            var categoriesDto = _mapper.Map<IReadOnlyList<CategoryDto>>(categories);
            return Ok(categoriesDto);
        }

        // GET: api/Categories/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            // استخدام الطريقة الجديدة - تجيب النشطة فقط
            var category = await _unitOfWork.Repository<Category>()
                .GetActiveByIdAsync(id, c => c.SubCategories, c => c.ParentCategory, c => c.Products);

            if (category == null)
                return NotFound();

            var categoryDto = _mapper.Map<CategoryDto>(category);
            return Ok(categoryDto);
        }

        // POST: api/Categories
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(CreateCategoryDto createCategoryDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var category = _mapper.Map<Category>(createCategoryDto);

            await _unitOfWork.Repository<Category>().AddAsync(category);
            await _unitOfWork.CompleteAsync();

            var categoryDto = _mapper.Map<CategoryDto>(category);
            return Ok(categoryDto);
        }

        // PUT: api/Categories/5
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(int id, CreateCategoryDto updateCategoryDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // نستخدم GetActiveByIdAsync عشان نضمن إن التصنيف موجود ونشط
            var category = await _unitOfWork.Repository<Category>().GetActiveByIdAsync(id);
            if (category == null)
                return NotFound();

            category.Name = updateCategoryDto.Name;
            category.Description = updateCategoryDto.Description;
            category.ImageUrl = updateCategoryDto.ImageUrl;
            category.ParentCategoryId = updateCategoryDto.ParentCategoryId;
            category.UpdatedAt = DateTime.UtcNow;

            _unitOfWork.Repository<Category>().Update(category);
            await _unitOfWork.CompleteAsync();

            var categoryDto = _mapper.Map<CategoryDto>(category);
            return Ok(categoryDto);
        }

        // DELETE: api/Categories/5 (Soft Delete)
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            // نستخدم GetActiveByIdAsync عشان نضمن إنه موجود ونشط قبل الحذف
            var category = await _unitOfWork.Repository<Category>().GetActiveByIdAsync(id);
            if (category == null)
                return NotFound();

            // Soft Delete
            category.IsDeleted = true;
            category.UpdatedAt = DateTime.UtcNow;

            _unitOfWork.Repository<Category>().Update(category);
            await _unitOfWork.CompleteAsync();

            return Ok(new { message = "تم حذف التصنيف بنجاح" });
        }

        // GET: api/Categories/paged?page=1&pageSize=10
        [HttpGet("paged")]
        public async Task<IActionResult> GetPaged([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            var categories = await _unitOfWork.Repository<Category>()
                .GetActivePagedAsync(page, pageSize, c => c.SubCategories);

            var totalCount = await _unitOfWork.Repository<Category>().CountActiveAsync();
            var categoriesDto = _mapper.Map<IReadOnlyList<CategoryDto>>(categories);

            return Ok(new
            {
                Data = categoriesDto,
                Page = page,
                PageSize = pageSize,
                TotalCount = totalCount,
                TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize)
            });
        }

        // GET: api/Categories/main (التصنيفات الرئيسية فقط)
        [HttpGet("main")]
        public async Task<IActionResult> GetMainCategories()
        {
            var categories = await _unitOfWork.Repository<Category>()
                .FindActiveAsync(c => c.ParentCategoryId == null);

            var categoriesDto = _mapper.Map<IReadOnlyList<CategoryDto>>(categories);
            return Ok(categoriesDto);
        }

        // GET: api/Categories/1/sub (التصنيفات الفرعية لتصنيف معين)
        [HttpGet("{id}/sub")]
        public async Task<IActionResult> GetSubCategories(int id)
        {
            var categories = await _unitOfWork.Repository<Category>()
                .FindActiveAsync(c => c.ParentCategoryId == id);

            var categoriesDto = _mapper.Map<IReadOnlyList<CategoryDto>>(categories);
            return Ok(categoriesDto);
        }
    }
}