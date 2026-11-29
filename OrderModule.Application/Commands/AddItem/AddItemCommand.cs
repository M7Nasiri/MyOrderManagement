using System;
using System.Collections.Generic;
using System.Text;
using MediatR;
using OrderModule.Application.common;

namespace OrderModule.Application.Commands.AddItem
{
    public record AddItemCommand(string productName, decimal amount):IRequest<Result<Guid>>;
}
