namespace Application.Responses;


    public class ApiResponse<T>
    {
        public T Data { get; set; } = default!;
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
    }


    public static class ApiResponse
    {
        public static ApiResponse<T> Success<T>(T data, string message = "") =>
            new ApiResponse<T> { Data = data, Success = true, Message = message };

        public static ApiResponse<T> Fail<T>(string message) =>
            new ApiResponse<T> { Data = default!, Success = false, Message = message };
    }
    

