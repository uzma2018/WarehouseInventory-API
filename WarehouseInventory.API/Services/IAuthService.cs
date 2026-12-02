using WarehouseInventory.API.DTOs;
using WarehouseInventory.API.Services.Results;

namespace WarehouseInventory.API.Services
{
    public interface IAuthService
    {
        Task<RegisterStatus> RegisterAsync(RegisterDTO registerDto);
        Task<LoginResult> LoginAsync(LoginDTO loginDto);
    }
}
