namespace BeanCode.Core.Exceptions
{
    public class BusinessException : Exception
    {
        public int StatusCode { get; set; }
        public BusinessException(string message, int statusCode) : base(message)
        {
            StatusCode = statusCode;
        }
        public static BusinessException BadRequest(string message) => new(message, 400);
        public static BusinessException NotFound(string message) => new(message, 404);
        public static BusinessException Forbid(string message) => new(message, 403);
        public static BusinessException Conflict(string message) => new(message, 409);
    }
}
