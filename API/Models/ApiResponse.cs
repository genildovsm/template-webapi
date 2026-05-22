namespace Api.Models
{
    public class ApiResponse<T>
    {
        public bool Success { get; set; } 
        public T? Data { get; set; } 
        public ApiError? Error { get; set; } 

        public static ApiResponse<T> OK(T data)
        {
            return new ApiResponse<T>
            {
                Success = true,
                Data = data,
                Error = null
            };
        }
         
        public static ApiResponse<T> Fail(ApiError error)
        {
            return new ApiResponse<T>
            {
                Success = false,
                Error = error
            };
        }
    }
}
