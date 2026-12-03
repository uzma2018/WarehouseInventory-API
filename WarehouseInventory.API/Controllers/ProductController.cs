using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WarehouseInventory.API.DTOs;
using WarehouseInventory.API.Services;
using WarehouseInventory.API.Services.Results;

namespace WarehouseInventory.API.Controllers
{
    [Authorize(Roles = "Admin")]
    [Route("api/[controller]")]
    [ApiController]

    public class ProductController(IProductService _productService) : ControllerBase
    {
        [AllowAnonymous]
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<ProductDTO>>),StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<IEnumerable<ProductDTO>>>> GetProducts()
        {
            var products = await _productService.GetAllAsync();
            var response = ApiResponse<IEnumerable<ProductDTO>>.Ok("Records are retrieved successfully", products);
            return Ok(response);
        }

        [AllowAnonymous]
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(ApiResponse<ProductDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>),StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<ProductDTO>>> GetProduct([FromRoute]int id)
        {
            if(id <= 0)
            {
                return BadRequest(ApiResponse<object>.BadRequest("Product ID must be greater than zero"));
            }

            var product = await _productService.GetAsync(id);

            if (product == null)
            {
                return NotFound(ApiResponse<object>.NotFound($"Product with ID {id} was not found"));
            }

            return Ok(ApiResponse<ProductDTO>.Ok("Product retrieved successfully",product));
        }
        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<ProductDTO>),StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<object>),StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse<ProductDTO>>> CreateProduct([FromBody]CreateProductDTO createProduct)
        {
            var result = await _productService.CreateAsync(createProduct);
            var productDto = result.ProductDTO;

            switch (result.Status)
            {
                case ProductCreateStatus.CategoryNotExists:
                    return NotFound(ApiResponse<object>.NotFound($"Product with CategoryID {createProduct.CategoryId} was not found"));
                case ProductCreateStatus.Duplicate:
                    return Conflict(ApiResponse<object>.Conflict($"Product cannot have same 'SKU'"));
                case ProductCreateStatus.Success: 
                    return CreatedAtAction(nameof(GetProduct),new {id = productDto!.Id },
                        ApiResponse<ProductDTO>.Created("Product created successfully",productDto));
                default: return StatusCode(500,
                        ApiResponse<object>.Error(500, "An error occured while creating product"));

            }
        }
        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(ApiResponse<ProductDTO>),StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse<ProductDTO>>> UpdateProduct([FromRoute]int id,[FromBody] UpdateProductDTO updateProduct)
        {
            if (id <= 0)
            {
                return BadRequest(ApiResponse<object>.BadRequest($"Product ID must be greater than zero"));
            }
            var result = await _productService.UpdateAsync(id,updateProduct);

            switch(result.Status)
            {
                case ProductUpdateStatus.NotFound:
                    return NotFound(ApiResponse<object>.NotFound($"Product with ID {id} was not found"));
                case ProductUpdateStatus.CategoryNotExists:
                    return NotFound(ApiResponse<object>.NotFound($"Product with CategoryID {updateProduct.CategoryId} was not found"));
                case ProductUpdateStatus.Success: 
                    return Ok(ApiResponse<ProductDTO>.Ok("Product updated successfully",result.ProductDTO));
                default: return StatusCode(500,
                        ApiResponse<object>.Error(500, "An error occured while updating product"));

            }
        }
        [HttpDelete("{id:int}")]
        [ProducesResponseType(typeof(ApiResponse<object>),StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse<object>>> DeleteProduct([FromRoute]int id)
        {
            if(id <= 0)
            {
                return BadRequest(ApiResponse<object>.BadRequest("Product ID must be greater than zero"));
            }
            var result = await _productService.DeleteAsync(id);
            
            switch(result)
            {
                case ProductDeleteStatus.NotFound:
                    return NotFound(ApiResponse<object>.NotFound($"Product with ID {id} was not found"));
                case ProductDeleteStatus.Success:
                    return Ok(ApiResponse<object>.Ok("Product deleted successfully"));
                default: 
                    return StatusCode(500,
                        ApiResponse<object>.Error(500, "An error occured while deleting product"));
            }
                
            }

        
    }
}
