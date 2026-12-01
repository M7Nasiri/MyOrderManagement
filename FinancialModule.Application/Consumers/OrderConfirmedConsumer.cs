using FinancialModule.Application.Abstraction;
using FinancialModule.Domain.Entities;
using FinancialModule.Domain.Entities.Repositories;
using MassTransit;
using Microsoft.Extensions.Logging;
using OrderManagement.Shared.Contracts.Events;
using System;
using System.Collections.Generic;
using System.Text;

namespace FinancialModule.Application.Consumers
{
    public class OrderConfirmedConsumer : IConsumer<OrderConfirmedIntegrationEvent>
    {
        private readonly IPaymentRepository _paymentRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<OrderConfirmedConsumer> _logger;

        public OrderConfirmedConsumer(IPaymentRepository paymentRepository, IUnitOfWork unitOfWork, ILogger<OrderConfirmedConsumer> logger)
        {
            _paymentRepository = paymentRepository;
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task Consume(ConsumeContext<OrderConfirmedIntegrationEvent> context)
        {


            //var message = context.Message;

            //var existingPayment = await _paymentRepository.GetByOrderId(message.OrderId, context.CancellationToken);
            //if (existingPayment != null)
            //{
            //    _logger.LogWarning("Payment for Order {OrderId} already exists. Skipping duplicate consumer execution.", message.OrderId);
            //    return;
            //}

            //var payment = new Payment(message.OrderId, message.UserId, message.TotalAmount);
            //_paymentRepository.Add(payment);

            //await _unitOfWork.SaveChangesAsync(context.CancellationToken);

            //_logger.LogInformation("Payment created successfully for Order {OrderId}. Publishing PaymentCompleted event.", message.OrderId);

            //await context.Publish(new PaymentCompletedIntegrationEvent(message.OrderId, payment.Id), context.CancellationToken);


            var message = context.Message;

            var existingPayment = await _paymentRepository.GetByOrderId(message.OrderId, context.CancellationToken);
            if (existingPayment != null)
            {
                _logger.LogWarning("Payment for Order {OrderId} already exists. Skipping duplicate consumer execution.", message.OrderId);
                return;
            }

            var payment = new Payment(message.OrderId, message.UserId, message.TotalAmount);
            _paymentRepository.Add(payment);

            await context.Publish(new PaymentCompletedIntegrationEvent(message.OrderId, payment.Id), context.CancellationToken);

            await _unitOfWork.SaveChangesAsync(context.CancellationToken);

            _logger.LogInformation("Payment created and PaymentCompleted event enqueued in Outbox for Order {OrderId}.", message.OrderId);


        }
    }
}
