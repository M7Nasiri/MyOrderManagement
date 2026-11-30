using System;
using System.Collections.Generic;
using System.Text;
using FinancialModule.Application.Abstraction;
using FinancialModule.Domain.Entities;
using FinancialModule.Domain.Entities.Repositories;
using MassTransit;
using OrderManagement.Shared.Contracts.Events;

namespace FinancialModule.Application.Consumers
{
    public class OrderConfirmedConsumer : IConsumer<OrderConfirmedIntegrationEvent>
    {
        private readonly IPaymentRepository _paymentRepository;
        private readonly IUnitOfWork _unitOfWork;

        public OrderConfirmedConsumer(IPaymentRepository paymentRepository, IUnitOfWork unitOfWork)
        {
            _paymentRepository = paymentRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task Consume(ConsumeContext<OrderConfirmedIntegrationEvent> context)
        {
            var message = context.Message;


            var payment = new Payment(message.OrderId, message.UserId, message.TotalAmount);
            _paymentRepository.Add(payment);
            await _unitOfWork.SaveChangesAsync();

            await context.Publish(new PaymentCompletedIntegrationEvent(message.OrderId, payment.Id));
        }
    }
}
