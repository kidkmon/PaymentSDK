
namespace KaizenStore
{
    public class APIResponse<T>
    {
        public bool IsSuccess { get; }
        public T Data { get; }
        public string ErrorMessage { get; }
        public int StatusCode { get; }

        private APIResponse(bool isSuccess, T data, string errorMessage, int statusCode)
        {
            IsSuccess = isSuccess;
            Data = data;
            ErrorMessage = errorMessage ?? string.Empty;
            StatusCode = statusCode;
        }

        public static APIResponse<T> Success(T data, int statusCode = 200)
        {
            return new APIResponse<T>(true, data, null, statusCode);
        }

        public static APIResponse<T> Failure(string errorMessage, int statusCode)
        {
            return new APIResponse<T>(false, default, errorMessage, statusCode);
        }
    }
}
