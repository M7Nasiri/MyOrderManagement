using FinancialModule.Query.PaymentAgg.DTOs;
using FinancialModule.Query.PaymentAgg.Query.GetAllPayment;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OrderManagement.Shared.Application.Interfaces.Authentication;
using OrderManagement.Shared.Contracts;

namespace OrderManagement.Api.Controllers
{
    [Route("")]
    [ApiController]
    public class PaymentsController(IMediator _mediator, ICurrentUserService _userService) : ControllerBase
    {
        [HttpGet("payments")]
        [ProducesResponseType(typeof(PaymentDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]


        public async Task<ActionResult<Result<PaymentDto>>> GetPayments( CancellationToken token)
        {
            var userId = _userService.UserId;
            var result = await _mediator.Send(new GetAllPaymentByUserIdQuery(userId));
            if (result.IsFailure)
            {
                return result.ErrorMessage switch
                {
                    "UserNotAuthenticated" =>
                        Unauthorized(new { success = false, message = "احراز هویت انجام نشده است." }),

                    "AccessDenied" =>
                        StatusCode(StatusCodes.Status403Forbidden, new
                        {
                            success = false,
                            message = "شما اجازه دسترسی به این سفارش را ندارید."
                        }),

                    "NotFound" =>
                        NotFound(new { success = false, message = "آیتمی  پیدا نشد." }),

                    "Empty" =>
                        Ok(new { success = true, message = "لیست خالی." }),
                    _ =>
                        BadRequest(new { success = false, message = result.ErrorMessage })
                };
            }   
                
            return Ok(result);
        }
    }
}
