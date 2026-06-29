namespace CP.Report.Domain.Shared.General
{
    public class ImportErrorInfo
    {
        public int? Code { get; set; }
        public string? Message { get; set; }
        public string? Details { get; set; }
        public ValidationErrorInfo[] ValidationErrors { get; set; }

        public ImportErrorInfo()
        {
        }

        public ImportErrorInfo(string message)
        {
            Message = message;
        }

        public ImportErrorInfo(string message, string details)
        {
            Message = message;
            Details = details;
        }

        public ImportErrorInfo(int code, string message, string details = null)
        {
            Code = code;
            Message = message;
            Details = details;
        }
    }

    public class ValidationErrorInfo
    {
        public string? Message { get; set; }
        public string? MemberName { get; set; }

        public ValidationErrorInfo() { }

        public ValidationErrorInfo(string message, string memberName = null)
        {
            Message = message;
            MemberName = memberName;
        }
    }
}
