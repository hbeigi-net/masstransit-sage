
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Orders.Infrastructure.Saga;

namespace Orders.Infrastructure.Persistence.EntityConfigs;

// this configuration is applied through assembly scanning, so if there is zero reference to it, that does not mean it is not used.
public class OrderStateDataConfigurations : IEntityTypeConfiguration<OrderStateData>
{
    public void Configure(EntityTypeBuilder<OrderStateData> builder)
    {
        builder.HasKey(x => x.CorrelationId);
        builder.HasIndex(x => x.OrderId).IsUnique();
        builder.Property(x => x.CurrentState).HasMaxLength(64);
        builder.Property(x => x.Amount).HasColumnType("decimal(18,2)");

        builder.ToTable("OrderStates", t => t.IsTemporal(temporal =>
        {
            temporal.HasPeriodStart("ValidFrom");
            temporal.HasPeriodEnd("ValidTo");
            temporal.UseHistoryTable("OrderStatesHistory");
        }));
    }
}