using Malaz.DAL.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Malaz.DAL.Configurations
{
    public class DepartmentConfiguration : IEntityTypeConfiguration<Department>
    {
        public void Configure(EntityTypeBuilder<Department> builder)
        {
            builder.ToTable("Departments");

            builder.HasKey(d => d.Id);

            builder.Property(d => d.Name)
                   .IsRequired()
                   .HasMaxLength(120);

            builder.Property(d => d.IsActive)
                   .IsRequired();

            builder.HasIndex(d => new { d.HospitalId, d.Name })
                   .IsUnique();

            builder.HasOne(d => d.Hospital)
                   .WithMany(h => h.Departments)
                   .HasForeignKey(d => d.HospitalId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}