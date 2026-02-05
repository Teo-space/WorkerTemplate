using WorkerTemplate.Core.Domain.Entities.Store;

namespace WorkerTemplate.Core.Interfaces.Infrastructure.Repositories;

public interface IOrderServiceRepository
{
    Task Save();

    Task<IReadOnlyList<Order>> GetNotProcessedOrdersForUpdate(int batchSize);
}
