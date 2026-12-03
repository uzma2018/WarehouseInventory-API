namespace WarehouseInventory.API.DTOs
{
    public class ApiResponse<T>
    {
        public int StatusCode { get; set; }
        public T? Data { get; set; }
        public string? Message { get; set; }
        public object? Errors{ get; set; }


        private static ApiResponse<T> Create(
            int statusCode, string message, T? data = default,object? errors = null)
        {
            var response = new ApiResponse<T>
            {
                StatusCode = statusCode,
                Data = data,
                Message = message,
                Errors = errors
            };
            return response;
        }
        public static ApiResponse<T> Ok(string message, T? data = default)
        {
           return Create(200,message, data);
        }
        public static ApiResponse<T> Created(string message, T? data)
        {
           return Create(201,message, data);
        }
        
        public static ApiResponse<T> BadRequest(string message)
        {
           return Create(400,message);
        }
        public static ApiResponse<T> Unauthorized(string message)
        {
           return Create(401,message);
        }
        public static ApiResponse<T> NotFound(string message)
        {
            return Create(404, message);
        }
        public static ApiResponse<T> Conflict(string message)
        {
           return Create(409,message);
        }
        public static ApiResponse<T> Error(int statusCode,string message,object? errors=null)
        {
           return Create(statusCode,message,errors : errors);
        }

        
    }
}