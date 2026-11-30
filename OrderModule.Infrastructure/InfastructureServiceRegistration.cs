using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OrderManagement.Shared.Contracts.Interfaces;
using OrderModule.Application.Abstraction;
using OrderModule.Infrastructure.Caching;
using System;
using System.Collections.Generic;
using System.Text;
using OrderModule.Domain.Entities.OrderAgg.Repositories;
using OrderModule.Infrastructure.OrderAgg;

namespace OrderModule.Infrastructure
{
    public static class InfastructureServiceRegistration
    {
        public static IServiceCollection AddInfastructureService(this IServiceCollection services, IConfiguration configuration)
        {

            services.AddStackExchangeRedisCache(options =>
            {
                options.Configuration = configuration["Redis:ConnectionString"];
                options.InstanceName = configuration["Redis:InstanceName"];
            });
            services.AddScoped<IUnitOfWork>(sp =>
                sp.GetRequiredService<OrderDbContext>());

            services.AddScoped<IOrderRepository,OrderRepository>();
            services.AddScoped<IOrderCacheInvalidator, RedisOrderCacheInvalidator>();
            services.AddScoped<IMyCacheService,RedisCacheService>();

            return services;
        }
    }
}
