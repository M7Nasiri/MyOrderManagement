using MassTransit;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

using MyOrderManagement.Shared.Domain;
using OrderModule.Application.Abstraction;
using OrderModule.Domain.Entities.OrderAgg;


namespace OrderModule.Infrastructure
{
    public class OrderDbContext : DbContext , IUnitOfWork
    {
        private readonly IMediator _mediator;
        private readonly IOrderCacheInvalidator _orderCacheInvalidator;
        private readonly ILogger<OrderDbContext> _logger;
        public OrderDbContext(DbContextOptions<OrderDbContext> options, IMediator mediator, IOrderCacheInvalidator orderCacheInvalidator, ILogger<OrderDbContext> logger) :base(options)
        {
            _mediator = mediator;
            _orderCacheInvalidator = orderCacheInvalidator;
            _logger = logger;
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(OrderDbContext).Assembly);
            modelBuilder.AddInboxStateEntity();
            modelBuilder.AddOutboxMessageEntity();
            modelBuilder.AddOutboxStateEntity();

            base.OnModelCreating(modelBuilder);
        }
        public DbSet<Order> Orders { get; set; }
        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            var affectedRows = await base.SaveChangesAsync(cancellationToken);

            if (affectedRows > 0)
            {
                var aggregateRoots = ChangeTracker
                    .Entries<AggregateRoot>()
                    .Where(x => x.Entity.DomainEvents.Any())
                    .Select(x => x.Entity)
                    .ToList();

                var domainEvents = aggregateRoots
                    .SelectMany(x => x.DomainEvents)
                    .ToList();

                aggregateRoots.ForEach(x => x.ClearDomainEvents());

                foreach (var domainEvent in domainEvents)
                {
                    await _mediator.Publish(domainEvent, cancellationToken);
                }

                try
                {
                    foreach (var aggregate in aggregateRoots)
                    {
                        if (aggregate is Order order)
                        {
                            await _orderCacheInvalidator.InvalidateUserCacheAsync(order.UserId, cancellationToken);
                        }
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Could not invalidate order cache after saving changes.");
                }
            }

            return affectedRows;


        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.LogTo(Console.WriteLine, LogLevel.Information);
          
        }
    }

}
