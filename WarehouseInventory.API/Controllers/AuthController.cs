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

    public class AuthController(IAuthService _authService) : ControllerBase
    {

        [HttpPost("register")]
        [ProducesResponseType(typeof(ApiResponse<object>),StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ApiResponse<object>),StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<object>),StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ApiResponse<object>),StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse<object>>> Register([FromBody] RegisterDTO registerDTO)
        {
            var result = await _authService.RegisterAsync(registerDTO);

            switch(result)
            {
                case RegisterStatus.EmailExists: 
                    return Conflict(ApiResponse<object>.Conflict("Email already Exists"));

                case RegisterStatus.Success: 
                    return Ok(ApiResponse<object>.Ok("Registered successfully"));

                default: return StatusCode(500, ApiResponse<object>.Error(500,"An error occured while registering"));
            }
        }


        [AllowAnonymous]
        [HttpPost("login")]
        [ProducesResponseType(typeof(ApiResponse<LoginResponseDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse<LoginResponseDTO>>> Login([FromBody] LoginDTO loginDTO)
        {
            var result = await _authService.LoginAsync(loginDTO);

            switch(result.Status)
            {
                case LoginStatus.Unauthorized: 
                    return Unauthorized(ApiResponse<object>.Unauthorized("Invalid Email or Password"));

                case LoginStatus.Success: 
                    return Ok(ApiResponse<LoginResponseDTO>.Ok("Logged in successfully",result.LoginResponse));

                default: return StatusCode(500, ApiResponse<object>.Error(500, "An error occured while login"));
            }
        }
    }
}
