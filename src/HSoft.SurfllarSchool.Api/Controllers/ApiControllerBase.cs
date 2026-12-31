using HSoft.SurfllarSchool.Application.Common;
using Microsoft.AspNetCore.Mvc;

namespace HSoft.SurfllarSchool.Api.Controllers
{
    public abstract class ApiControllerBase : ControllerBase
    {
        protected IActionResult ProblemFrom(AppError error)
        {
            var statusCode = error.Type switch
            {
                AppErrorType.NotFound => StatusCodes.Status404NotFound,
                AppErrorType.Conflict => StatusCodes.Status409Conflict,
                _ => StatusCodes.Status400BadRequest
            };

            return Problem(detail: error.Message, statusCode: statusCode);
        }
    }
}
