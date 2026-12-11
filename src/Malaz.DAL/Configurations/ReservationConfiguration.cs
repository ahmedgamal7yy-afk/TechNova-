using Malaz.DAL.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Malaz.DAL.Configurations
{
    public class ReservationConfiguration : IEntityTypeConfiguration<Reservation>
    {
        public void Configure(EntityTypeBuilder<Reservation> builder)
        {
            builder.ToTable("Reservations", t =>
            {
                t.HasCheckConstraint("CK_Reservations_ExpiresAt", "[ExpiresAt] > [CreatedAt]");
            });

            builder.HasKey(r => r.Id);

            builder.Property(r => r.Status)
                   .IsRequired();

            builder.Property(r => r.CreatedAt)
                   .IsRequired();

            builder.Property(r => r.ExpiresAt)
                   .IsRequired();

            builder.HasIndex(r => new { r.UserId, r.Status });
            builder.HasIndex(r => new { r.Status, r.ExpiresAt });

            builder.HasOne(r => r.Bed)
                   .WithMany(b => b.Reservations)
                   .HasForeignKey(r => r.BedId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(r => r.User)
                   .WithMany(u => u.RequestedReservations)
                   .HasForeignKey(r => r.UserId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(r => r.ConfirmedByUser)
                   .WithMany(u => u.ConfirmedReservations)
                   .HasForeignKey(r => r.ConfirmedByUserId)
                   .OnDelete(DeleteBehavior.SetNull);
        }
    }
}