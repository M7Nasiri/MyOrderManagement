using System;
using System.Collections.Generic;
using System.Text;
using MediatR;
using OrderModule.Application.common;

namespace OrderModule.Application.Commands.AddItem
{
    internal class AddItemCommandHandler : IRequestHandler<AddItemCommand,Result<Guid>>
    {
        public Task<Result<Guid>> Handle(AddItemCommand request, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }
    }
}
