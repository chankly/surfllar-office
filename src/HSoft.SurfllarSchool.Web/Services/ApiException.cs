namespace HSoft.SurfllarSchool.Web.Services
{
    public sealed class ApiException : Exception
    {
        public int StatusCode { get; }
        public IReadOnlyList<string> Errors { get; }

        public ApiException(int statusCode, string message, IReadOnlyList<string>? errors = null)
            : base(message)
        {
            StatusCode = statusCode;
            Errors = errors ?? [];
        }
    }
}
