namespace Ecclesia.Models
{
    public class ApiResponse<T>
    {
        public bool Success { get; set; }
        public T? Data { get; set; }
        public string? Message { get; set; }
        public ErrorResponse? Error { get; set; }

        public static ApiResponse<T> Ok(T data, string message = "Success")
        {
            return new ApiResponse<T>
            {
                Success = true,
                Data = data,
                Message = message
            };
        }

        public static ApiResponse<T> Fail(ErrorResponse error)
        {
            return new ApiResponse<T>
            {
                Success = false,
                Error = error
            };
        }

        public static ApiResponse<T> Fail(string message, int statusCode = 500)
        {
            return new ApiResponse<T>
            {
                Success = false,
                Error = new ErrorResponse(statusCode, message)
            };
        }
    }

    public class ApiResponse
    {
        public bool Success { get; set; }
        public string? Message { get; set; }
        public ErrorResponse? Error { get; set; }

        public static ApiResponse Ok(string message = "Success")
        {
            return new ApiResponse
            {
                Success = true,
                Message = message
            };
        }

        public static ApiResponse Fail(ErrorResponse error)
        {
            return new ApiResponse
            {
                Success = false,
                Error = error
            };
        }

        public static ApiResponse Fail(string message, int statusCode = 500)
        {
            return new ApiResponse
            {
                Success = false,
                Error = new ErrorResponse(statusCode, message)
            };
        }
    }
}