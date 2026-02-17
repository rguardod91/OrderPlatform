using FluentAssertions;
using Moq;
using OrderPlatform.Application.Abstractions;
using OrderPlatform.Application.Orders.Commands;
using OrderPlatform.Domain.Orders;

namespace UnitTests.Application.Orders
{
    public class CreateOrderCommandHandlerTests
    {
        private readonly Mock<IOrderRepository> _repositoryMock;
        private readonly CreateOrderCommandHandler _handler;

        public CreateOrderCommandHandlerTests()
        {
            _repositoryMock = new Mock<IOrderRepository>();
            _handler = new CreateOrderCommandHandler(_repositoryMock.Object);
        }

        [Fact]
        public async Task Handle_Should_Create_Order_And_Save()
        {
            // Arrange
            var command = new CreateOrderCommand(
                Guid.NewGuid(),
                new List<CreateOrderItemDto>
                {
                new("Laptop", 1000, 1)
                });

            _repositoryMock
                .Setup(r => r.AddAsync(It.IsAny<Order>(), It.IsAny<CancellationToken>()))
                .Returns(Task.CompletedTask);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.Should().NotBeEmpty();

            _repositoryMock.Verify(
                r => r.AddAsync(It.IsAny<Order>(), It.IsAny<CancellationToken>()),
                Times.Once);
        }
    }
}