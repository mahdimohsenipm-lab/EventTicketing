
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Reservation.Domain.Entities;

namespace Reservation.Infrastructure.Configurations;

public class ReservationItemConfiguration
    : IEntityTypeConfiguration<ReservationItem>
{
    public void Configure(EntityTypeBuilder<ReservationItem> builder)
    {
        builder.ToTable("ReservationItems", table =>
        {
            table.HasCheckConstraint(
                "CK_ReservationItems_Quantity",
                "[Quantity] > 0");

            table.HasCheckConstraint(
                "CK_ReservationItems_Prices",
                "[UnitPrice] >= 0 AND [TotalPrice] >= 0");
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.UnitPrice)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(x => x.TotalPrice)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.HasIndex(x => x.ReservationId);

        builder.HasIndex(x => x.TicketTypeId);

        builder.HasMany(x => x.Tickets)
            .WithOne(x => x.ReservationItem)
            .HasForeignKey(x => x.ReservationItemId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
