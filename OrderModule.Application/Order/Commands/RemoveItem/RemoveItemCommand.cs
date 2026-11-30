using System;
using System.Collections.Generic;
using System.Text;
using MediatR;
using OrderManagement.Shared.Contracts;

namespace OrderModule.Application.Order.Commands.RemoveItem
{
    public record RemoveItemCommand(Guid ItemId):IRequest<Result>;
}
