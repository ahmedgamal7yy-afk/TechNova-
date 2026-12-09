using Malaz.DAL.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Malaz.DAL.Configurations;

public class ApplicationUserConfiguration : IEntityTypeConfiguration<ApplicationUser>
{
    public void Configure(EntityTypeBuilder<ApplicationUser> builder)
    {
        builder.Property(u => u.FullName)
               .IsRequired()
               .HasMaxLength(150);

        builder.Property(u => u.NationalId)
               .IsRequired()
               .HasMaxLength(14);

        builder.Property(u => u.IsActive)
               .IsRequired();

        builder.HasIndex(u => u.NationalId)
               .IsUnique();

        builder.HasOne(u => u.Hospital)
               .WithMany(h => h.Receptionists)
               .HasForeignKey(u => u.HospitalId)
               .OnDelete(DeleteBehavior.SetNull);
    }
}