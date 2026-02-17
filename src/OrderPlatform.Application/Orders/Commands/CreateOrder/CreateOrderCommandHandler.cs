using MediatR;
using OrderPlatform.Application.Abstractions;
using OrderPlatform.Domain.Orders;

namespace OrderPlatform.Application.Orders.Commands
{
    public class CreateOrderCommandHandler : IRequestHandler<CreateOrderCommand, Guid>
    {
        private readonly IOrderRepository _repository;

        public CreateOrderCommandHandler(IOrderRepository repository)
        {
            _repository = repository;
        }

        public async Task<Guid> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
        {
            var items = request.Items
                .Select(i => new OrderItem(i.ProductName, i.UnitPrice, i.Quantity))
                .ToList();

            var order = Order.Create(request.CustomerId, items);

            await _repository.AddAsync(order, cancellationToken);

            return order.Id;
        }
    }
}