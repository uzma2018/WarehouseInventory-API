using WarehouseInventory.API.DTOs;

namespace WarehouseInventory.API.Services.Results
{
    public class LoginResult
    {
        public LoginStatus Status { get; set; }
        public LoginResponseDTO? LoginResponse { get; set; }
    }
}
