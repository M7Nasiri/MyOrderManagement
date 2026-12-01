using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using MyOrderManagement.Shared.Domain;
using MyOrderManagement.Shared.Domain.Exceptions;
using OrderModule.Domain.Consts;
using OrderModule.Domain.Entities.OrderAgg.Events;

namespace OrderModule.Domain.Entities.OrderAgg
{
    public class Order :AggregateRoot
    {
        private readonly List<OrderItem> _items = new();
        public Guid UserId { get; private set; }
        public OrderStatus Status { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public decimal TotalAmount => _items.Sum(x=>x.Amount);

        public IReadOnlyCollection<OrderItem> Items =>
            _items.AsReadOnly();

        private Order()
        {
            
        }

        public Order(Guid userId)
        {
            if (userId == Guid.Empty)
                throw new OrderManagementDomainException("user id is invalid.");
            Id = Guid.NewGuid();
            CreatedAt = DateTime.UtcNow;
            Status = OrderStatus.Pending;
            UserId = userId;
        }

        public static Order CreateOrder(Guid userId)
        {
            return new Order(userId);
        }
        public void AddItem(string productName,decimal amount)
        {
            var item = _items.FirstOrDefault(x => x.ProductName.Equals(productName));
            if (item != null)
                throw new OrderManagementDomainException("Product has been added before");


            _items.Add(new OrderItem(Id, productName, amount));
            AddDomainEvent(new OrderItemAddedDomainEvent(Id,productName));
        }

        public void RemoveItem(Guid itemId)
        {
            if(itemId == Guid.Empty)
                throw new OrderManagementDomainException("item id cannot be empty");

            var item =
                _items.FirstOrDefault(
                    x => x.Id == itemId);

            if (item is null)
                return;

            _items.Remove(item);
        }
        public void Clear()
        {
            _items.Clear();
        }

        public void Confirm()
        {
            if(Status != OrderStatus.Pending)
                throw new OrderManagementDomainException("You can't change status");
            if(_items.Count == 0)
                throw new OrderManagementDomainException("Empty order can not be confirmed.");


            Status = OrderStatus.Confirmed;

        }
        public void Processing()
        {
            if(Status != OrderStatus.Confirmed)
                throw new OrderManagementDomainException("You can't change status");
            Status = OrderStatus.Processing;

        }



    }
}
