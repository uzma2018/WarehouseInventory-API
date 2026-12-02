using System.ComponentModel.DataAnnotations;
using System.Text;

namespace WarehouseInventory.API.CustomAttributes
{
    public class MaxUtf8ByteLengthAttribute(int maxBytes) : ValidationAttribute
    {
        public override bool IsValid(object? value)
        {
            if(value is not string password)
            {
                return true;
            }
            return Encoding.UTF8.GetByteCount(password) <= maxBytes;
        }
    }
}
