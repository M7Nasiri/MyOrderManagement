using FinancialModule.Query.PaymentAgg.DTOs;
using FinancialModule.Query.PaymentAgg.Query.GetAllPayment;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OrderManagement.Api.Extensions;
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


        public async Task<IActionResult> GetPayments( CancellationToken token)
        {
            var userId = _userService.UserId;
            var result = await _mediator.Send(new GetAllPaymentByUserIdQuery(userId));
            return result.ToActionResult();

        }
    }
}
