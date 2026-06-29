namespace CP.Report.Domain.Shared.General
{
    public static class RequestContext
    {
        public static AsyncLocal<string> CurrentHandler = new();
    }
}
