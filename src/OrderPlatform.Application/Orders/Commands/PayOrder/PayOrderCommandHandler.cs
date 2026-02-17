using MediatR;
using OrderPlatform.Application.Abstractions;

namespace OrderPlatform.Application.Orders.Commands
{
    public class PayOrderCommandHandler : IRequestHandler<PayOrderCommand>
    {
        private readonly IOrderRepository _repository;

        public PayOrderCommandHandler(IOrderRepository repository)
        {
            _repository = repository;
        }

        public async Task Handle(PayOrderCommand request, CancellationToken cancellationToken)
        {
            var order = await _repository.GetByIdAsync(request.OrderId, cancellationToken);

            if (order is null)
                throw new KeyNotFoundException("Order not found.");

            order.Pay();

            await _repository.UpdateAsync(order, cancellationToken);
        }

    }
}