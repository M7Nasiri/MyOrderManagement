using System;
using System.Collections.Generic;
using System.Text;
using MediatR;
using OrderManagement.Shared.Contracts;

namespace OrderModule.Application.Order.Commands.ConfirmOrder
{
    public record ConfirmOrderCommand(Guid UserId) : IRequest<Result>;
}
