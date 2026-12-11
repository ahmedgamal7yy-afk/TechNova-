using Malaz.DAL.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Malaz.DAL.Configurations
{
    public class BedConfiguration : IEntityTypeConfiguration<Bed>
    {
        public void Configure(EntityTypeBuilder<Bed> builder)
        {
            builder.ToTable("Beds");

            builder.HasKey(b => b.Id);

            builder.Property(b => b.BedCode)
                   .IsRequired()
                   .HasMaxLength(50);

            builder.Property(b => b.BedType)
                   .IsRequired();

            builder.Property(b => b.Status)
                   .IsRequired();

            builder.Property(b => b.RowVersion)
                   .IsRowVersion();

            builder.HasIndex(b => new { b.DepartmentId, b.BedCode })
                   .IsUnique();

            builder.HasIndex(b => new { b.DepartmentId, b.BedType, b.Status });

            builder.HasOne(b => b.Department)
                   .WithMany(d => d.Beds)
                   .HasForeignKey(b => b.DepartmentId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}