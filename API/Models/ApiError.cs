namespace Api.Models
{
    public class ApiError(string code, string message, List<string> details)
    {
        public string Code { get; set; } = code;
        public string Message { get; set; } = message;
        public List<string> Details { get; set; } = details ?? [];
    }
}
