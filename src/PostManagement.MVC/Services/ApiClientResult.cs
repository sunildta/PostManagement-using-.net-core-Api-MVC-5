namespace PostManagement.MVC.Services
{
    public class ApiClientResult<T>
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public T Data { get; set; }

        public static ApiClientResult<T> Ok(T data, string message)
        {
            return new ApiClientResult<T> { Success = true, Data = data, Message = message };
        }

        public static ApiClientResult<T> Fail(string message)
        {
            return new ApiClientResult<T> { Success = false, Message = message };
        }
    }
}
