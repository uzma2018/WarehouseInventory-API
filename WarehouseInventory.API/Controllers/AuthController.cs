using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WarehouseInventory.API.DTOs;
using WarehouseInventory.API.Services;
using WarehouseInventory.API.Services.Results;

namespace WarehouseInventory.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class AuthController(IAuthService _authService) : ControllerBase
    {

        [HttpPost("register")]
        public async Task<ActionResult> Register([FromBody] RegisterDTO registerDTO)
        {
            var result = await _authService.RegisterAsync(registerDTO);

            switch(result)
            {
                case RegisterStatus.EmailExists: 
                    return Conflict("Email already Exists");

                case RegisterStatus.Success: 
                    return Ok("Registered Successfully");

                default: return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }
       
        
        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<ActionResult<LoginResponseDTO>> Login([FromBody] LoginDTO loginDTO)
        {
            var result = await _authService.LoginAsync(loginDTO);

            switch(result.Status)
            {
                case LoginStatus.Unauthorized: 
                    return Unauthorized("Invalid Email or Password");

                case LoginStatus.Success: 
                    return Ok(result.LoginResponse);

                default: return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }
    }
}
