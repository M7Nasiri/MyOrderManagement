using OrderModule.Domain.Consts;
using OrderModule.Domain.Entities.OrderAgg;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace OrderModule.Query.OrderAgg.DTOs
{
    public class OrderDto
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public OrderStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public List<OrderItemDto> Items { get; set; } = new();
        public decimal TotalAmount => Items.Sum(x => x.Amount);

        public OrderDto()
        {
            
        }
        public OrderDto(Guid id, Guid userId, OrderStatus status, List<OrderItemDto> items)
        {
            Id = id;
            UserId = userId;
            Status = status;
            CreatedAt = DateTime.UtcNow;
            Items = items;
        }
    }
}
