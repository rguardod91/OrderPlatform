using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using OrderPlatform.Domain.Common;

namespace OrderPlatform.Domain.Orders.Events
{
    public class OrderPaidEvent : IDomainEvent
    {
        public Guid OrderId { get; }
        public decimal TotalAmount { get; }
        public DateTime OccurredOn { get; }

        public OrderPaidEvent(Guid orderId, decimal totalAmount)
        {
            OrderId = orderId;
            TotalAmount = totalAmount;
            OccurredOn = DateTime.UtcNow;
        }
    }
}