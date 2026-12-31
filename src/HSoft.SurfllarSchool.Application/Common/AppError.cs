namespace HSoft.SurfllarSchool.Application.Common
{
    public enum AppErrorType
    {
        BadRequest,
        NotFound,
        Conflict
    }

    public sealed record AppError(AppErrorType Type, string Message)
    {
        public static AppError BadRequest(string message) => new(AppErrorType.BadRequest, message);
        public static AppError NotFound(string message) => new(AppErrorType.NotFound, message);
        public static AppError Conflict(string message) => new(AppErrorType.Conflict, message);
    }
}
