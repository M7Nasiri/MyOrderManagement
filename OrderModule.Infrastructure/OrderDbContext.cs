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
            var changedEntries = ChangeTracker.Entries()
                   .Where(e =>
                       e.State is EntityState.Added
                           or EntityState.Modified
                           or EntityState.Deleted)
                   .ToList();

            // UserId سفارش‌هایی که خود Order تغییر کرده است.
            var affectedUserIds = changedEntries
                .Where(e => e.Entity is Order)
                .Select(e => ((Order)e.Entity).UserId)
                .Where(userId => userId != Guid.Empty)
                .ToHashSet();

            // OrderId آیتم‌هایی که اضافه، ویرایش یا حذف شده‌اند.
            var changedOrderIds = changedEntries
                .Where(e => e.Entity is OrderItem)
                .Select(e => ((OrderItem)e.Entity).OrderId)
                .Where(orderId => orderId != Guid.Empty)
                .Distinct()
                .ToList();

            if (changedOrderIds.Count > 0)
            {
                // باید قبل از base.SaveChangesAsync اجرا شود؛ ممکن است Order حذف شود.
                var itemOwners = await Orders
                    .IgnoreQueryFilters()
                    .Where(order => changedOrderIds.Contains(order.Id))
                    .Select(order => new
                    {
                        order.Id,
                        order.UserId
                    })
                    .ToListAsync(cancellationToken);

                foreach (var owner in itemOwners)
                {
                    if (owner.UserId != Guid.Empty)
                        affectedUserIds.Add(owner.UserId);
                }

                // اگر Order نیز در همین Unit of Work جدید اضافه شده باشد،
                // هنوز در دیتابیس نیست؛ UserId آن را از ChangeTracker می‌گیریم.
                var trackedOrders = changedEntries
                    .Where(e => e.Entity is Order)
                    .Select(e => (Order)e.Entity)
                    .Where(order => changedOrderIds.Contains(order.Id))
                    .Select(order => order.UserId)
                    .Where(userId => userId != Guid.Empty);

                foreach (var userId in trackedOrders)
                    affectedUserIds.Add(userId);
            }

            // اول ذخیرهٔ تغییرات دیتابیس
            var affectedRows = await base.SaveChangesAsync(cancellationToken);

            if (affectedRows > 0)
            {
                var aggregateRoots = ChangeTracker
                    .Entries<AggregateRoot>()
                    .Where(entry => entry.Entity.DomainEvents.Any())
                    .Select(entry => entry.Entity)
                    .ToList();

                var domainEvents = aggregateRoots
                    .SelectMany(aggregate => aggregate.DomainEvents)
                    .ToList();

                // پاک‌کردن eventها بعد از موفقیت SaveChanges
                foreach (var aggregate in aggregateRoots)
                    aggregate.ClearDomainEvents();

                foreach (var domainEvent in domainEvents)
                    await _mediator.Publish(domainEvent, cancellationToken);

                // یک بار برای هر کاربر، نه یک بار برای هر Entity
                foreach (var userId in affectedUserIds)
                {
                    try
                    {
                        await _orderCacheInvalidator
                            .InvalidateUserCacheAsync(userId, cancellationToken);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(
                            ex,
                            "Could not invalidate order cache for user {UserId}.",
                            userId);
                    }
                }
            }

            return affectedRows;

        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            //optionsBuilder.LogTo(Console.WriteLine, LogLevel.Information);
          
        }
    }

}
