using MediatR;

namespace OrderPlatform.Application.Orders.Commands
{
public record PayOrderCommand(Guid OrderId) : IRequest;
}