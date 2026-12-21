
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Reservation.Domain.Entities;

namespace Reservation.Infrastructure.Configurations;

public class ReservationConfiguration : IEntityTypeConfiguration<Reservations>
{
    public void Configure(EntityTypeBuilder<Reservations> builder)
    {
        builder.ToTable("Reservations", table =>
        {
            table.HasCheckConstraint(
                "CK_Reservations_TotalPrice",
                "[TotalPrice] >= 0");
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.ReservationNumber)
            .IsRequired()
            .HasMaxLength(50);

        builder.HasIndex(x => x.ReservationNumber)
            .IsUnique();

        builder.Property(x => x.TotalPrice)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(x => x.Status)
            .IsRequired();

        builder.Property(x => x.CreatedAt)
            .IsRequired();

        builder.HasIndex(x => x.UserId);

        builder.HasIndex(x => new
        {
            x.Status,
            x.ExpiresAt
        });

        builder.HasMany(x => x.Items)
            .WithOne(x => x.Reservation)
            .HasForeignKey(x => x.ReservationId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
