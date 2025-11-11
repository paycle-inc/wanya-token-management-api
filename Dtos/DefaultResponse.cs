namespace TokenManagementAPI.Helpers
{
    public class DefaultResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; }
    }
    public class DefaultErrorResponse : DefaultResponse
    {
        public string Error { get; set; }
    }
    public class DefaultErrorResponseExtended : DefaultErrorResponse
    {
        public object Details { get; set; }
    }
}

