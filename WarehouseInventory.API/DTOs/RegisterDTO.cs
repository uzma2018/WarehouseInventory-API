using System.ComponentModel.DataAnnotations;
using WarehouseInventory.API.CustomAttributes;

namespace WarehouseInventory.API.DTOs
{
    public class RegisterDTO
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;
        [Required]
        [MaxLength(100)]
        [RegularExpression(@".*\S.*", ErrorMessage = "UserName cannot contain only whitespace.")]
        public  string Name { get; set; } = string.Empty;
        [Required]
        [Length(8, 64)]
        [MaxUtf8ByteLength(72, ErrorMessage = "Password cannot exceed 72 UTF-8 bytes.")]
        public  string Password { get; set; } = string.Empty;
    }
}
