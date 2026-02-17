namespace OrderPlatform.Domain.Orders
{
    public class OrderItem
    {
        public Guid Id { get; private set; }
        public string ProductName { get; private set; }
        public decimal UnitPrice { get; private set; }
        public int Quantity { get; private set; }

        public decimal Total => UnitPrice * Quantity;

        private OrderItem() { }

        public OrderItem(string productName, decimal unitPrice, int quantity)
        {
            if (string.IsNullOrWhiteSpace(productName))
                throw new ArgumentException("Product name is required.");

            if (unitPrice <= 0)
                throw new ArgumentException("Unit price must be greater than zero.");

            if (quantity <= 0)
                throw new ArgumentException("Quantity must be greater than zero.");

            Id = Guid.NewGuid();
            ProductName = productName;
            UnitPrice = unitPrice;
            Quantity = quantity;
        }
    }
}