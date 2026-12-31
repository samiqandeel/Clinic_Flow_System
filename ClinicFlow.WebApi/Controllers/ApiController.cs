using ClinicFlow.domain.Common.Results;

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace ClinicFlow.WebApi.Controllers;

// ‏الأب لكل الـ controllers: هنا بس بنحوّل أخطاء Result لرد HTTP.
[ApiController]
public abstract class ApiController : ControllerBase
{
    // ‏دي الـ method اللي الـ controllers بتناديها.
    protected ActionResult ToProblem(List<Error> errors)
    {
        if (errors.Count == 0)
        {
            return Problem();
        }

        if (errors.All(error => error.Type == ErrorKind.Validation))
        {
            return ToValidationProblem(errors);
        }

        return ToStatusProblem(errors[0]);
    }

    // ‏خطأ واحد: نوعه بيحدد الـ status code.
    private ObjectResult ToStatusProblem(Error error)
    {
        var statusCode = error.Type switch
        {
            ErrorKind.Validation => StatusCodes.Status400BadRequest,
            ErrorKind.Autherization => StatusCodes.Status401Unauthorized,
            ErrorKind.Forbidden => StatusCodes.Status403Forbidden,
            ErrorKind.Notfound => StatusCodes.Status404NotFound,
            ErrorKind.Conflict => StatusCodes.Status409Conflict,
            _ => StatusCodes.Status500InternalServerError
        };

        return Problem(statusCode: statusCode, title: error.Code, detail: error.Discription);
    }

    // ‏أخطاء validation: بنرجّعها كلها مجمّعة باسم الحقل ومعاها 400.
    private ActionResult ToValidationProblem(List<Error> errors)
    {
        var modelState = new ModelStateDictionary();

        foreach (var error in errors)
        {
            // ‏لو الحقل له أكتر من خطأ، بيتجمعوا تحت نفس الاسم.
            modelState.AddModelError(error.Code, error.Discription);
        }

        return ValidationProblem(modelState);
    }
}
