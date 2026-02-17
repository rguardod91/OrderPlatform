using FluentAssertions;
using OrderPlatform.Domain.Orders;

namespace UnitTests.Domain.orders
{
    public class OrderTests
    {
        [Fact]
        public void Create_Should_Create_Order_With_Correct_Total()
        {
            // Arrange
            var items = new List<OrderItem>
        {
            new("Laptop", 1000, 1),
            new("Mouse", 50, 2)
        };

            // Act
            var order = Order.Create(Guid.NewGuid(), items);

            // Assert
            order.TotalAmount.Should().Be(1100);
            order.Status.Should().Be(OrderStatus.Pending);
        }

        [Fact]
        public void Create_Should_Throw_When_No_Items()
        {
            // Act
            var act = () => Order.Create(Guid.NewGuid(), new List<OrderItem>());

            // Assert
            act.Should().Throw<ArgumentException>();
        }

        [Fact]
        public void Pay_Should_Change_Status_To_Paid()
        {
            // Arrange
            var order = CreateValidOrder();

            // Act
            order.Pay();

            // Assert
            order.Status.Should().Be(OrderStatus.Paid);
        }

        [Fact]
        public void Pay_Should_Throw_When_Order_Is_Cancelled()
        {
            // Arrange
            var order = CreateValidOrder();
            order.Cancel();

            // Act
            var act = () => order.Pay();

            // Assert
            act.Should().Throw<InvalidOperationException>();
        }

        [Fact]
        public void Cancel_Should_Throw_When_Order_Is_Paid()
        {
            // Arrange
            var order = CreateValidOrder();
            order.Pay();

            // Act
            var act = () => order.Cancel();

            // Assert
            act.Should().Throw<InvalidOperationException>();
        }

        [Fact]
        public void Create_Should_Add_Domain_Event()
        {
            // Arrange
            var items = new List<OrderItem>
        {
            new("Laptop", 1000, 1)
        };

            // Act
            var order = Order.Create(Guid.NewGuid(), items);

            // Assert
            order.DomainEvents.Should().HaveCount(1);
        }

        private static Order CreateValidOrder()
        {
            return Order.Create(Guid.NewGuid(),
                new List<OrderItem>
                {
                new("Laptop", 1000, 1)
                });
        }
    }
}