using FluentAssertions;
using Moq;
using OrderPlatform.Application.Abstractions;
using OrderPlatform.Application.Orders.Commands;
using OrderPlatform.Domain.Orders;

namespace UnitTests.Application.Orders
{
    public class PayOrderCommandHandlerTests
    {
        private readonly Mock<IOrderRepository> _repositoryMock;
        private readonly PayOrderCommandHandler _handler;

        public PayOrderCommandHandlerTests()
        {
            _repositoryMock = new Mock<IOrderRepository>();
            _handler = new PayOrderCommandHandler(_repositoryMock.Object);
        }

        [Fact]
        public async Task Handle_Should_Pay_Order_And_Update()
        {
            // Arrange
            var order = Order.Create(Guid.NewGuid(),
                new List<OrderItem> { new("Laptop", 1000, 1) });

            _repositoryMock
                .Setup(r => r.GetByIdAsync(order.Id, It.IsAny<CancellationToken>()))
                .ReturnsAsync(order);

            _repositoryMock
                .Setup(r => r.UpdateAsync(order, It.IsAny<CancellationToken>()))
                .Returns(Task.CompletedTask);

            var command = new PayOrderCommand(order.Id);

            // Act
            await _handler.Handle(command, CancellationToken.None);

            // Assert
            order.Status.Should().Be(OrderStatus.Paid);

            _repositoryMock.Verify(
                r => r.UpdateAsync(order, It.IsAny<CancellationToken>()),
                Times.Once);
        }

        [Fact]
        public async Task Handle_Should_Throw_When_Order_Not_Found()
        {
            // Arrange
            var command = new PayOrderCommand(Guid.NewGuid());

            _repositoryMock
                .Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync((Order?)null);

            // Act
            var act = () => _handler.Handle(command, CancellationToken.None);

            // Assert
            await act.Should().ThrowAsync<KeyNotFoundException>();
        }
    }
}