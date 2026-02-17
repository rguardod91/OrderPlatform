using OrderPlatform.Domain.Common;
using OrderPlatform.Domain.Orders.Events;

namespace OrderPlatform.Domain.Orders
{

    public class Order : AggregateRoot
    {
        private readonly List<OrderItem> _items = new();

        public Guid CustomerId { get; private set; }
        public OrderStatus Status { get; private set; }
        public decimal TotalAmount { get; private set; }

        public IReadOnlyCollection<OrderItem> Items => _items.AsReadOnly();

        public byte[] RowVersion { get; private set; } = default!; // Concurrency

        private Order() : base(Guid.Empty) { }

        private Order(Guid id, Guid customerId) : base(id)
        {
            if (customerId == Guid.Empty)
                throw new ArgumentException("CustomerId cannot be empty.");

            CustomerId = customerId;
            Status = OrderStatus.Pending;
        }

        public static Order Create(Guid customerId, List<OrderItem> items)
        {
            if (items == null || !items.Any())
                throw new ArgumentException("Order must contain at least one item.");

            var order = new Order(Guid.NewGuid(), customerId);

            foreach (var item in items)
                order._items.Add(item);

            order.CalculateTotal();

            order.AddDomainEvent(new OrderCreatedEvent(order.Id, order.CustomerId, order.TotalAmount));

            return order;
        }

        public void Pay()
        {
            if (Status == OrderStatus.Cancelled)
                throw new InvalidOperationException("Cannot pay a cancelled order.");

            if (Status == OrderStatus.Paid)
                throw new InvalidOperationException("Order is already paid.");

            Status = OrderStatus.Paid;

            AddDomainEvent(new OrderPaidEvent(Id, TotalAmount));
        }

        public void Cancel()
        {
            if (Status == OrderStatus.Paid)
                throw new InvalidOperationException("Cannot cancel a paid order.");

            if (Status == OrderStatus.Cancelled)
                throw new InvalidOperationException("Order is already cancelled.");

            Status = OrderStatus.Cancelled;
        }

        private void CalculateTotal()
        {
            TotalAmount = _items.Sum(i => i.Total);
        }
    }
}