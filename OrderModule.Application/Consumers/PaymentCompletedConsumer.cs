using MassTransit;
using Microsoft.Extensions.Logging;
using OrderManagement.Shared.Contracts.Events;
using OrderModule.Application.Abstraction;
using OrderModule.Domain.Entities.OrderAgg.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderModule.Application.Consumers
{
    public class PaymentCompletedConsumer : IConsumer<PaymentCompletedIntegrationEvent>
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<PaymentCompletedConsumer> _logger;

        public PaymentCompletedConsumer(
            IOrderRepository orderRepository,
            IUnitOfWork unitOfWork,
            ILogger<PaymentCompletedConsumer> logger)
        {
            _orderRepository = orderRepository;
            _unitOfWork = unitOfWork;
            _logger = logger;
        }


        public async Task Consume(ConsumeContext<PaymentCompletedIntegrationEvent> context)
        {
            
            var message = context.Message;

            var order = await _orderRepository.GetOrderById(message.OrderId, context.CancellationToken);
            if (order == null)
            {
                _logger.LogWarning("Order {OrderId} not found while processing PaymentCompleted event.", message.OrderId);
                return;
            }

            try
            {
                order.Processing(); 


                await _unitOfWork.SaveChangesAsync(context.CancellationToken);
                _logger.LogInformation("Order {OrderId} successfully processed and marked as Completed.", order.Id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to update order status for Order {OrderId}.", order.Id);
                throw;
            }
        }
    }
}
