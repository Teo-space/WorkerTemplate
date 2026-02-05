using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WorkerTemplate.Core.Domain.Entities.Store;

namespace WorkerTemplate.Infrastructure.Persistence.EntityFramework.Configurations.StoreDbContext;

public class OrderEfConfig : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.ToTable("ORDER").HasKey(x => x.OrderId);

        //Индекс под запрос
        //.Where(order => order.IsFinished == false && order.IsStatusReported == false)
        //.OrderBy(x => x.StatusProcessed)
        //.Take(batchSize)
        builder.HasIndex(x => new { x.IsFinished, x.IsStatusReported, x.StatusProcessed }).IsDescending(false, false, false);

        builder.Property(x => x.OrderId).HasColumnName("ORDER_ID");

        builder.Property(x => x.UserId).HasColumnName("USER_ID");
        builder.Property(x => x.Email).HasColumnName("EMAIL");

        builder.Property(x => x.Date).HasColumnName("DATE");

        builder.Property(x => x.DeliveryType).HasColumnName("DELIVERY_TYPE_ID");

        builder.Property(x => x.IsFinished).HasColumnName("L_FINISHED");

        builder.Property(x => x.OrderStatus).HasColumnName("ORDER_STATUS_ID");

        builder.Property(x => x.StatusProcessed).HasColumnName("STATUS_PROCESSED");

        builder.Property(x => x.IsStatusReported).HasColumnName("L_STATUS_REPORTED");
    }
}
