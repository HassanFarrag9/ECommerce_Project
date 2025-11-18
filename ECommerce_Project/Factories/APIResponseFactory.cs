using Microsoft.AspNetCore.Mvc;
using Shared.ErrorModels;

namespace ECommerce_Project.Factories
{
    public static class APIResponseFactory
    {
        public static IActionResult GenerateApiValidationErrorResponse(ActionContext context)
        {
            var Errors = context.ModelState.Where(m => m.Value.Errors.Any())
                   .Select(S => new ValidationErrors()
                   {
                       Filed=S.Key,
                       Errors=S.Value.Errors.Select(E => E.ErrorMessage)

                   });
            var Response = new ValidationErrorToReturn()
            {
                ValidationErrors=Errors

            };
            return new BadRequestObjectResult(Response);

        }
    }
}
