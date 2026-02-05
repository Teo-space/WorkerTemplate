using Microsoft.EntityFrameworkCore;
using WorkerTemplate.Core.Domain.Entities.Store;
using WorkerTemplate.Core.Domain.Enums;
using WorkerTemplate.Core.Interfaces.Infrastructure.Repositories;
using WorkerTemplate.Infrastructure.Persistence.EntityFramework.DbContexts;

namespace WorkerTemplate.Infrastructure.Persistence.Repositories;

internal sealed record OrderServiceRepository(StoreDbContext StoreDbContext) : IOrderServiceRepository
{
    public Task Save() => StoreDbContext.SaveChangesAsync();

    public async Task<IReadOnlyList<Order>> GetNotProcessedOrdersForUpdate(int batchSize)
    {
        //Данный запрос совпадает с сортировкой в индексе
        //.HasIndex(x => new { x.IsFinished, x.IsStatusReported, x.StatusProcessed }).IsDescending(false, false, false)
        return await StoreDbContext.Orders
            .Where(order => order.IsFinished == false && order.IsStatusReported == false)
            .Where(order => order.OrderStatus > OrderStatus.InWork)
            .OrderBy(x => x.StatusProcessed)
            .Take(batchSize)
            .ToListAsync();
    }
}
