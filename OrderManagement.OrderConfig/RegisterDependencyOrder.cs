using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Extensions.DependencyInjection;
using OrderModule.Application.Order.Commands.AddItem;
using OrderModule.Application.Order.Repository;
using OrderModule.Query.OrderAgg.Query.GetAllOrdersByUserId;

namespace OrderModule.Query
{
    public static class RegisterDependencyOrder
    {
        public static void OrderConfig(this IServiceCollection services)
        {
            services.AddScoped<ICacheOrderRepository, CachedOrderRepository>();

            services.AddMediatR(cfg =>
            {
                cfg.RegisterServicesFromAssembly(typeof(AddItemCommand).Assembly);

                cfg.RegisterServicesFromAssembly(typeof(GetAllOrdersByUserIdQuery).Assembly);
            });
        }
    }
}
