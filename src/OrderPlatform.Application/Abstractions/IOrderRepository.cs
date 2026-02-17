using OrderPlatform.Domain.Orders;
namespace OrderPlatform.Application.Abstractions
{
    public interface IOrderRepository
    {
        Task AddAsync(Order order, CancellationToken cancellationToken);
        Task<Order?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
        Task UpdateAsync(Order order, CancellationToken cancellationToken);

    }
}