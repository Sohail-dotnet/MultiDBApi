using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using MultiDbApi.Core.Entities;
using MultiDbApi.Core.Interfaces;
using MultiDbApi.WebApi.DTOs;

namespace MultiDbApi.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriesController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ILogger<CategoriesController> _logger;

    public CategoriesController(IUnitOfWork unitOfWork, IMapper mapper, ILogger<CategoriesController> logger)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<CategoryDto>>> GetCategories()
    {
        try
        {
            var categories = await _unitOfWork.Categories.GetAllAsync();
            var categoryDtos = new List<CategoryDto>();
            
            foreach (var category in categories)
            {
                var dto = _mapper.Map<CategoryDto>(category);
                var products = await _unitOfWork.Products.GetProductsByCategoryAsync(category.Id);
                dto.ProductCount = products.Count();
                categoryDtos.Add(dto);
            }

            return Ok(categoryDtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving categories");
            return StatusCode(500, "An error occurred while retrieving categories");
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<CategoryDto>> GetCategory(int id)
    {
        try
        {
            var category = await _unitOfWork.Categories.GetByIdAsync(id);
            if (category == null)
            {
                return NotFound($"Category with ID {id} not found");
            }

            var dto = _mapper.Map<CategoryDto>(category);
            var products = await _unitOfWork.Products.GetProductsByCategoryAsync(id);
            dto.ProductCount = products.Count();

            return Ok(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving category {CategoryId}", id);
            return StatusCode(500, "An error occurred while retrieving the category");
        }
    }

    [HttpGet("{id}/with-products")]
    public async Task<ActionResult<CategoryWithProductsDto>> GetCategoryWithProducts(int id)
    {
        try
        {
            var category = await _unitOfWork.Categories.GetCategoryWithProductsAsync(id);
            if (category == null)
            {
                return NotFound($"Category with ID {id} not found");
            }

            return Ok(_mapper.Map<CategoryWithProductsDto>(category));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving category with products {CategoryId}", id);
            return StatusCode(500, "An error occurred while retrieving the category");
        }
    }

    [HttpPost]
    public async Task<ActionResult<CategoryDto>> CreateCategory(CreateCategoryDto createCategoryDto)
    {
        try
        {
            var category = _mapper.Map<Category>(createCategoryDto);
            await _unitOfWork.Categories.AddAsync(category);
            await _unitOfWork.SaveChangesAsync();

            var dto = _mapper.Map<CategoryDto>(category);
            dto.ProductCount = 0;

            return CreatedAtAction(nameof(GetCategory), new { id = category.Id }, dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating category");
            return StatusCode(500, "An error occurred while creating the category");
        }
    }

    [HttpPut("{id}")]
    public async Task<ActionResult> UpdateCategory(int id, UpdateCategoryDto updateCategoryDto)
    {
        try
        {
            var category = await _unitOfWork.Categories.GetByIdAsync(id);
            if (category == null)
            {
                return NotFound($"Category with ID {id} not found");
            }

            _mapper.Map(updateCategoryDto, category);
            await _unitOfWork.Categories.UpdateAsync(category);
            await _unitOfWork.SaveChangesAsync();

            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating category {CategoryId}", id);
            return StatusCode(500, "An error occurred while updating the category");
        }
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteCategory(int id)
    {
        try
        {
            var category = await _unitOfWork.Categories.GetByIdAsync(id);
            if (category == null)
            {
                return NotFound($"Category with ID {id} not found");
            }

            if (await _unitOfWork.Categories.HasProductsAsync(id))
            {
                return BadRequest("Cannot delete category with existing products");
            }

            await _unitOfWork.Categories.DeleteAsync(category);
            await _unitOfWork.SaveChangesAsync();

            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting category {CategoryId}", id);
            return StatusCode(500, "An error occurred while deleting the category");
        }
    }
}