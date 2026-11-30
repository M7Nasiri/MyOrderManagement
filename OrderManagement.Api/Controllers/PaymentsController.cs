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
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentsController(IMediator _mediator, ICurrentUserService _userService) : ControllerBase
    {
        [HttpGet("payments")]
        [Authorize]
        [ProducesResponseType(typeof(PaymentDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]

        public async Task<ActionResult<Result<PaymentDto>>> GetOrders(Guid userId, CancellationToken token)
        {
            var result = await _mediator.Send(new GetAllPaymentByUserIdQuery(userId));
            if (result == null)
                return NotFound();
            return Ok(result);
        }
    }
}
