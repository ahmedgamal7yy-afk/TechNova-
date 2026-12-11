using Malaz.DAL.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Malaz.DAL.Configurations
{
    public class HospitalConfiguration : IEntityTypeConfiguration<Hospital>
    {
        public void Configure(EntityTypeBuilder<Hospital> builder)
        {
            builder.ToTable("Hospitals", t =>
            {
                t.HasCheckConstraint("CK_Hospitals_MaxArrivalMinutes", "[MaxArrivalMinutes] > 0");
            });

            builder.HasKey(h => h.Id);

            builder.Property(h => h.Name)
                   .IsRequired()
                   .HasMaxLength(150);

            builder.Property(h => h.Address)
                   .IsRequired()
                   .HasMaxLength(250);

            builder.Property(h => h.Latitude)
                   .IsRequired();

            builder.Property(h => h.Longitude)
                   .IsRequired();

            builder.Property(h => h.MaxArrivalMinutes)
                   .IsRequired();

            builder.Property(h => h.IsActive)
                   .IsRequired();

            builder.HasIndex(h => new { h.HospitalTypeId, h.IsActive });

            builder.HasOne(h => h.HospitalType)
                   .WithMany(ht => ht.Hospitals)
                   .HasForeignKey(h => h.HospitalTypeId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}