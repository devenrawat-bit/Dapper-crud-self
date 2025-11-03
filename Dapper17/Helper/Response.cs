namespace Dapper17.Helper
{
    public class Response
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
    }
    public class ResponseData<T> :Response
    {
      public T? Data { get; set; }      
    }
}
