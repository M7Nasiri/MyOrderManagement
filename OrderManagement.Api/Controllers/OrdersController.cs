
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OrderManagement.Shared.Application.Interfaces.Authentication;
using OrderManagement.Shared.Contracts;
using OrderModule.Application.Order.Commands.AddItem;
using OrderModule.Application.Order.Commands.RemoveItem;
using System.Net;
using OrderManagement.Api.Extensions;
using OrderModule.Application.Order.Commands.ConfirmOrder;
using OrderModule.Application.DTOs;
using OrderModule.Query.OrderAgg.Query.GetAllOrdersByUserId;
using OrderModule.Query.OrderAgg.Query.GetOrderById;
using OrderModule.Query.OrderAgg.Query.GetOrderByUserId;
using OrderModule.Application.Order.Repository;
namespace OrderManagement.Api.Controllers
{
    [Route("")]
    [ApiController]
    public class OrdersController(IMediator _mediator,ICurrentUserService _userService
         ) : ControllerBase
    {

        [HttpGet("cart/{orderId:guid}")]
        [ProducesResponseType(typeof(OrderDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> GetOrderById(Guid orderId)
        {
            var userId = _userService.UserId;
            var result = await _mediator.Send(new GetOrderByIdQuery(orderId, userId));
            return result.ToActionResult();
        }

        [HttpPost("cart/items")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> AddItem([FromBody] AddItemCommand command)
        {
            var result = await _mediator.Send(command);
            if (result.IsFailure) return result.ToActionResult();
            return StatusCode(StatusCodes.Status201Created, result);
        }

        [HttpDelete("cart/items/{itemId:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> RemoveItem(Guid itemId)
        {
            var result = await _mediator.Send(new RemoveItemCommand(itemId));
            if (result.IsFailure) return result.ToActionResult();
            return NoContent();
        }

        [HttpPut("confirm")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
         public async Task<IActionResult> Confirm()
        {
            var userId = _userService.UserId;
            var result = await _mediator.Send(new ConfirmOrderCommand(userId));
            return result.ToActionResult();
        }

        [HttpGet("orders")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetOrders()
        {
            var userId = _userService.UserId;
            var result = await _mediator.Send(new GetAllOrdersByUserIdQuery(userId));
            return result.ToActionResult();
        }
    }
}
