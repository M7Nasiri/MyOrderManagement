using System;
using System.Collections.Generic;
using System.Text;
using FinancialModule.Query.PaymentAgg.Query.GetAllPayment;
using Microsoft.Extensions.DependencyInjection;
namespace OrderManagement.FinancialConfig
{
    public static class FinancialRegisterDependency
    {
        public static void FinancialConfig(this IServiceCollection services)
        {
            services.AddMediatR(cfg =>
            {
                

                cfg.RegisterServicesFromAssembly(typeof(GetAllPaymentByUserIdQuery).Assembly);
            });
        }
    }
}
