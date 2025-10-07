using Microsoft.AspNetCore.Mvc.Filters;
using SM.API.Response;

namespace SM.API.Filters;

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

    context.Result = AppResponse.UnprocessableEntity(details: details);
  }

  public void OnActionExecuted(ActionExecutedContext context) {
  }
}