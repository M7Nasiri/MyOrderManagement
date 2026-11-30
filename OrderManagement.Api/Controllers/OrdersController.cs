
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
        public async Task<ActionResult<Result<OrderDto?>>> GetOrderById(Guid orderId)
        {
            var userId = _userService.UserId;
            var result = await _mediator.Send(new GetOrderByIdQuery(orderId, userId));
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

                    "OrderNotFound" =>
                        NotFound(new { success = false, message = " سفارش پیدا نشد." }),

                    _ =>
                        BadRequest(new { success = false, message = result.ErrorMessage })
                };
            }
            return Ok(result);
        }



        [HttpPost("cart/items")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> AddItem([FromBody] AddItemCommand command)
        {
            var result = await _mediator.Send(new AddItemCommand(command.ProductName,command.Amount));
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
                    _ =>
                        BadRequest(new { success = false, message = result.ErrorMessage })
                };
            }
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

                    "PendingOrderNotFound" =>
                        NotFound(new { success = false, message = "سفارش در انتظار برای کاربر پیدا نشد." }),

                    "OrderItemNotFound" =>
                        NotFound(new { success = false, message = "آیتم موردنظر در سفارش پیدا نشد." }),

                    _ =>
                        BadRequest(new { success = false, message = result.ErrorMessage })
                };
            }
            return StatusCode(StatusCodes.Status204NoContent, result);
        }

        [HttpPut("orders/confirm")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> Confirm()
        {
            var userId = _userService.UserId;
            var result = await _mediator.Send(new ConfirmOrderCommand(userId));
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

                    "PendingOrderNotFound" =>
                        NotFound(new { success = false, message = "سفارش در انتظار برای کاربر پیدا نشد." }),

                    _ =>
                        BadRequest(new { success = false, message = result.ErrorMessage })
                };
            }
            return Ok(result);
        }

        [HttpGet("orders")]
        [ProducesResponseType(typeof(OrderDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]


        public async Task<ActionResult<Result<OrderDto>>> GetOrders(CancellationToken token)
        {
            var userId = _userService.UserId;
            var result = await _mediator.Send(new GetAllOrdersByUserIdQuery(userId));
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

                    "OrderNotFound" =>
                        NotFound(new { success = false, message = "سفارش  برای کاربر پیدا نشد." }),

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
