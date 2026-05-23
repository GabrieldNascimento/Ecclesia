namespace Ecclesia.Models
{
    public class ErrorResponse
    {
        public int StatusCode { get; set; }
        public string Message { get; set; } = string.Empty;
        public string? TraceId { get; set; }
        public Dictionary<string, string[]>? ValidationErrors { get; set; }

        public ErrorResponse() { }

        public ErrorResponse(int statusCode, string message)
        {
            StatusCode = statusCode;
            Message = message;
        }

        public ErrorResponse(int statusCode, string message, string traceId)
        {
            StatusCode = statusCode;
            Message = message;
            TraceId = traceId;
        }
    }
}