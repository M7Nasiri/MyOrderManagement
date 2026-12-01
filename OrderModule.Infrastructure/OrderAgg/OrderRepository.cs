using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using OrderModule.Application.Abstraction;
using OrderModule.Domain.Consts;
using OrderModule.Domain.Entities.OrderAgg;
using OrderModule.Domain.Entities.OrderAgg.Repositories;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace OrderModule.Infrastructure.OrderAgg
{
    public class OrderRepository :IOrderRepository
    {
        private readonly OrderDbContext _context;
        private readonly IOrderCacheInvalidator _orderCacheInvalidator;
        public OrderRepository(OrderDbContext context, IOrderCacheInvalidator orderCacheInvalidator)
        {
            _context = context;
            _orderCacheInvalidator = orderCacheInvalidator;
        }


        public Task<Order?> GetPendingOrderByUserId(Guid userId, CancellationToken cancellationToken)
        {
            return _context.Orders.Include(o=>o.Items)
                .FirstOrDefaultAsync(o => o.UserId == userId && o.Status == OrderStatus.Pending,cancellationToken);
        }

        public Task<Order?> GetOrderById(Guid id, CancellationToken cancellationToken)
        {
            return _context.Orders.Include(o => o.Items)
                .FirstOrDefaultAsync(o => o.Id == id,cancellationToken);
        }

        public Task<List<Order>> GetOrdersByUserId(Guid userId, CancellationToken cancellationToken)
        {
            return _context.Orders.Include(o => o.Items)
                .AsNoTracking().Where(o => o.UserId == userId).ToListAsync(cancellationToken);
        }

        public void Add(Order order)
        {
            _context.Orders.Add(order);
        }

        public async Task ChangeStatus(Guid orderId,Guid userId,OrderStatus status, CancellationToken token)
        {
            _context.Orders.Where(o => o.Id == orderId).ExecuteUpdateAsync(setters => setters
                .SetProperty(o => o.Status, status),token);
            await _orderCacheInvalidator
                .InvalidateUserCacheAsync(userId, token);

        }

      
    }
}
