using OrderPlatform.Domain.Common;

namespace OrderPlatform.Domain.Orders.Events
{
    public class OrderCreatedEvent : IDomainEvent
    {
        public Guid OrderId { get; }
        public Guid CustomerId { get; }
        public decimal TotalAmount { get; }
        public DateTime OccurredOn { get; }

        public OrderCreatedEvent(Guid orderId, Guid customerId, decimal totalAmount)
        {
            OrderId = orderId;
            CustomerId = customerId;
            TotalAmount = totalAmount;
            OccurredOn = DateTime.UtcNow;
        }
    }
}