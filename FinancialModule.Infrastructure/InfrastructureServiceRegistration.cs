using System;
using System.Collections.Generic;
using System.Text;
using FinancialModule.Application.Abstraction;
using FinancialModule.Domain.Entities.Repositories;
using FinancialModule.Infrastructure.FinancialAgg;
using Microsoft.Extensions.DependencyInjection;

namespace FinancialModule.Infrastructure
{
    public static class InfrastructureServiceRegistration
    {
        public static void PaymentAddInfrastructureService(this IServiceCollection services)
        {
            services.AddScoped<IPaymentRepository, PaymentRepository>();
            services.AddScoped<IUnitOfWork>(sp =>
                sp.GetRequiredService<FinancialDbContext>());
        }
    }
}
