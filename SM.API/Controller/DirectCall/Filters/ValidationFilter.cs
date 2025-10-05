using Microsoft.AspNetCore.Mvc.Filters;
using SM.API.Controller.DirectCall.Contracts.Response;

namespace SM.API.Controller.DirectCall.Filters;

public class ValidationFilter : IActionFilter {
  public void OnActionExecuting(ActionExecutingContext context) {
    if (context.ModelState.IsValid) {
      return;
    }

    var details = context.ModelState
      .Where(x => x.Value?.Errors.Count > 0)
      .ToDictionary(
        kvp => kvp.Key,
        kvp => kvp.Value!.Errors.Select(e => e.ErrorMessage).ToArray()
      );

    context.Result = CustomResponse.UnprocessableEntity(details: details);
  }

  public void OnActionExecuted(ActionExecutedContext context) {
  }
}