using System;
using System.Collections.Generic;
using System.Text;
using MediatR;
using OrderManagement.Shared.Contracts;


namespace OrderModule.Application.Order.Commands.AddItem
{
    public record AddItemCommand(string ProductName, decimal Amount):IRequest<Result<Guid>>;
}
