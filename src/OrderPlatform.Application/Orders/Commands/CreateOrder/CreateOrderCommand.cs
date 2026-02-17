using MediatR;

namespace OrderPlatform.Application.Orders.Commands
{

    public record CreateOrderCommand(
        Guid CustomerId,
        List<CreateOrderItemDto> Items
    ) : IRequest<Guid>;

    public record CreateOrderItemDto(
        string ProductName,
        decimal UnitPrice,
        int Quantity
    );
}