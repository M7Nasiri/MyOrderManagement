using Microsoft.AspNetCore.Mvc;
using OrderManagement.Shared.Contracts;

namespace OrderManagement.Api.Extensions
{
    public static class ResultExtensions
    {
        public static IActionResult ToActionResult(this Result result)
        {
            if (result.IsSuccess)
            {
                return new NoContentResult(); // یا Ok اگر دیتایی هست
            }

            return result.ErrorMessage switch
            {
                "UserNotAuthenticated" =>
                    new UnauthorizedObjectResult(new { success = false, message = "احراز هویت انجام نشده است." }),

                "AccessDenied" =>
                    new ObjectResult(new { success = false, message = "شما اجازه دسترسی به این سفارش را ندارید." })
                        { StatusCode = StatusCodes.Status403Forbidden },

                "OrderNotFound" or "PendingOrderNotFound" or "OrderItemNotFound" =>
                    new NotFoundObjectResult(new { success = false, message = "مورد نظر یافت نشد." }),

                "Empty" =>
                    new OkObjectResult(new { success = true, message = "لیست خالی است." }),

                _ =>
                    new BadRequestObjectResult(new { success = false, message = result.ErrorMessage })
            };
        }

        public static IActionResult ToActionResult<T>(this Result<T> result)
        {
            if (result.IsSuccess)
            {
                return new OkObjectResult(new { success = true, data = result.Value });
            }

            return ((Result)result).ToActionResult();
        }
    }
}
