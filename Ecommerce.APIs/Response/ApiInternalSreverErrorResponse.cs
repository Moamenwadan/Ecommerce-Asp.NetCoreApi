namespace Ecommerce.APIs.Response
{
    public class ApiInternalSreverErrorResponse : ApiErrorResponse
    {
        public int Status { get; set; }
        public string? Message { get; set; }
        public string? Details { get; set; }
        public ApiInternalSreverErrorResponse(int status, string? message = null,string? details="Internal Server Error") : base(status, message)
        {
            Status = status;
            Message = message;
            Details = details;
        }

    }
}
