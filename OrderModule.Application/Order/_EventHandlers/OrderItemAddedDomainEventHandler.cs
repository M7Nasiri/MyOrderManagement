using MediatR;
using Microsoft.Extensions.Logging;
using OrderModule.Domain.Entities.OrderAgg.Events;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderModule.Application.Order._EventHandlers
{
    public class OrderItemAddedDomainEventHandler : INotificationHandler<OrderItemAddedDomainEvent>
    {
        private readonly ILogger<OrderItemAddedDomainEventHandler> _logger;

        public OrderItemAddedDomainEventHandler(ILogger<OrderItemAddedDomainEventHandler> logger)
        {
            _logger = logger;
        }

        public Task Handle(OrderItemAddedDomainEvent notification, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Product {Product} with Order Id {OrderId} has been added", notification.ProductName, notification.OrderId);
            return Task.CompletedTask;
        }
    }
}
