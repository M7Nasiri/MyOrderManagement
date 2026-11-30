
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OrderManagement.Shared.Application.Interfaces.Authentication;
using OrderManagement.Shared.Contracts;
using OrderModule.Application.Order.Commands.AddItem;
using OrderModule.Application.Order.Commands.RemoveItem;
using System.Net;
using OrderModule.Application.Order.Commands.ConfirmOrder;
using OrderModule.Application.DTOs;
using OrderModule.Query.OrderAgg.Query.GetAllOrdersByUserId;
using OrderModule.Query.OrderAgg.Query.GetOrderById;
using OrderModule.Query.OrderAgg.Query.GetOrderByUserId;
using OrderModule.Application.Order.Repository;
namespace OrderManagement.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController(IMediator _mediator,ICurrentUserService _userService
        ,ICacheOrderRepository _cacheOrderRepository ) : ControllerBase
    {
        [HttpGet("cart/{orderId:guid}")]
        [ProducesResponseType(typeof(OrderDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<Result<OrderDto?>>> GetOrderById(Guid orderId)
        {
            var userId = _userService.UserId;
            var result = await _mediator.Send(new GetOrderByIdQuery(orderId, userId));
            if (result.IsFailure)
            {
                if (result.ErrorMessage == "AccessDenied")
                    return StatusCode(StatusCodes.Status403Forbidden, result);
                return NotFound();
            }
            return Ok(result);
        }



        [HttpPost("cart/items")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> AddItem([FromBody] AddItemCommand command)
        {
            var result = await _mediator.Send(new AddItemCommand(command.ProductName,command.Amount));
            if (result.IsFailure) return StatusCode(StatusCodes.Status400BadRequest, result);
            return StatusCode(StatusCodes.Status201Created, result);
        }

        [HttpDelete("cart/items/{itemId:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> RemoveItem(Guid itemId)
        {
            var result = await _mediator.Send(new RemoveItemCommand(itemId));
            if(result.IsFailure)
                return NotFound();
            return StatusCode(StatusCodes.Status204NoContent, result);
        }

        [HttpPut("orders/confirm")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Confirm()
        {
            var userId = _userService.UserId;
            var result = await _mediator.Send(new ConfirmOrderCommand(userId));
            if (result.IsFailure)
            {
                if (result.ErrorMessage == "AccessDenied")
                    return StatusCode(StatusCodes.Status403Forbidden, result);
                return StatusCode(StatusCodes.Status400BadRequest, result);
            }
            return Ok(result);
        }

        [HttpGet("orders")]
        [Authorize]
        [ProducesResponseType(typeof(OrderDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]

        public async Task<ActionResult<Result<OrderDto>>> GetOrders(Guid userId,CancellationToken token)
        {
            var result = await _cacheOrderRepository.GetOrdersByUserId(userId,token);
            if (result.IsFailure)
            {
                if (result.ErrorMessage == "AccessDenied")
                    return StatusCode(StatusCodes.Status403Forbidden, result);
                return NotFound();
            }
            return Ok(result);
        }
    }
}
