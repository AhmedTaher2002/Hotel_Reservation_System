using Microsoft.AspNetCore.Http;
using Hotel.Services.ResultPattern;
using Microsoft.AspNetCore.Mvc;

namespace Hotel.Presentation.Helpers
{
    /// <summary>
    /// One place that turns a service result into an HTTP response: the payload goes straight into the
    /// body on success, and a failure becomes RFC 7807 ProblemDetails with the status the error code names.
    /// </summary>
    public static class ApiResults
    {
        public static IActionResult From<T>(ControllerBase controller, ResultT<T> result) where T : class
            => result.IsSuccess ? controller.Ok(result.Data) : From(controller, (Result)result);

        public static IActionResult From(ControllerBase controller, Result result)
            => result.IsSuccess ? controller.NoContent() : Problem(controller, result.Error);

        public static IActionResult Problem(ControllerBase controller, Error error)
        {
            var status = StatusFor(error.Code);
            return controller.Problem(statusCode: status, title: TitleFor(status), detail: error.Message);
        }

        private static int StatusFor(ErrorCode code) => code switch
        {
            ErrorCode.NotFound => StatusCodes.Status404NotFound,
            ErrorCode.AlreadyExists => StatusCodes.Status409Conflict,
            ErrorCode.NotAvailable => StatusCodes.Status409Conflict,
            ErrorCode.InvalidData => StatusCodes.Status400BadRequest,
            ErrorCode.Unauthorized => StatusCodes.Status401Unauthorized,
            _ => StatusCodes.Status500InternalServerError
        };

        private static string TitleFor(int status) => status switch
        {
            StatusCodes.Status400BadRequest => "Invalid request",
            StatusCodes.Status401Unauthorized => "Not authorized",
            StatusCodes.Status404NotFound => "Not found",
            StatusCodes.Status409Conflict => "Conflict",
            _ => "Unexpected error"
        };
    }
}
