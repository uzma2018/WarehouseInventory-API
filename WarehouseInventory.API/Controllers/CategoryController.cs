using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WarehouseInventory.API.DTOs;
using WarehouseInventory.API.Services;
using WarehouseInventory.API.Services.Results;

namespace WarehouseInventory.API.Controllers
{
    [Authorize(Roles = "Admin")]
    [Route("api/category")]
    [ApiController]
    public class CategoryController(ICategoryService _categoryService) : ControllerBase
    {
        [AllowAnonymous]
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<CategoryDTO>>),StatusCodes.Status200OK)]

        public async Task<ActionResult<ApiResponse<IEnumerable<CategoryDTO>>>> GetCategories()
        {
            var categories = await _categoryService.GetAllAsync();
            var response = ApiResponse<IEnumerable<CategoryDTO>>.Ok("Records are retrieved successfully",categories);
            return Ok(response);
        }

        [AllowAnonymous]
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(ApiResponse<CategoryDTO>),StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>),StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>),StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<CategoryDTO>>> GetCategory(int id)
        {
            if(id <= 0)
            {
                return BadRequest(ApiResponse<object>.BadRequest("Category ID must be greater than zero"));
            }
            var category= await _categoryService.GetByIdAsync(id);
            if(category == null)
            {
                return NotFound(ApiResponse<object>.NotFound($"Category with ID {id} was not found"));
            }
            return Ok(ApiResponse<CategoryDTO>.Ok("Category retrieved successfully",category));
        }
        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<CategoryDTO>),StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse<CategoryDTO>>> CreateCategory(CreateCategoryDTO createCategory)
        {
            var result = await _categoryService.CreateAsync(createCategory);

            var categoryDto = result.CategoryDTO;
            

            switch (result.Status)
            {
                case CategoryCreateStatus.NameExists :
                    return Conflict(ApiResponse<object>.Conflict(
                        $"A category with the name '{createCategory.Name}' already exists"));

                case CategoryCreateStatus.Success:
                    return CreatedAtAction(
                        nameof(GetCategory),
                        new { id = categoryDto!.Id },
                        ApiResponse<CategoryDTO>.Created("Category created successfully",categoryDto));

                default:
                    return StatusCode(500, 
                        ApiResponse<object>.Error(500,"An error occured while creating category"));
            }
        }

        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(ApiResponse<CategoryDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse<CategoryDTO>>> UpdateCategory(int id,UpdateCategoryDTO updateCategory)
        {
            if (id <= 0) 
            {
                return BadRequest(ApiResponse<object>.BadRequest("Category ID must be greater than zero"));
            }

            var result = await _categoryService.UpdateAsync(id, updateCategory);

            switch(result.Status)
            {
                case CategoryUpdateStatus.NotFound:
                    return NotFound(ApiResponse<object>.NotFound($"Category with ID {id} was not found"));
                case CategoryUpdateStatus.DuplicateName:
                    return Conflict(ApiResponse<object>.Conflict(
                       $"A category with the name '{updateCategory.Name}' already exists"));
                case CategoryUpdateStatus.Success:
                    return Ok(ApiResponse<CategoryDTO>.Ok("Category updated successfully",result.CategoryDTO));
                default:
                    return StatusCode(500,
                        ApiResponse<object>.Error(500, "An error occured while updating category"));
            }
        }

        [HttpDelete("{id:int}")]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse<object>>> DeleteCategory(int id)
        {
            if (id <= 0) 
            {
                return BadRequest(ApiResponse<object>.BadRequest("Category ID must be greater than zero"));
            }

            var result = await _categoryService.DeleteAsync(id);

            return result switch
            {
                CategoryDeleteStatus.NotFound => NotFound(ApiResponse<object>.NotFound($"Category with ID {id} was not found")),
                CategoryDeleteStatus.HasProducts => Conflict(ApiResponse<object>.Conflict(
                                    "Cannot delete this category because " +
                                    "it is currently linked to products")),
                CategoryDeleteStatus.Success => Ok(ApiResponse<object>.Ok("Category deleted successfully")),
                _ => StatusCode(500,
                        ApiResponse<object>.Error(500, "An error occured while deleting category"))
            };
        }
    }
}
