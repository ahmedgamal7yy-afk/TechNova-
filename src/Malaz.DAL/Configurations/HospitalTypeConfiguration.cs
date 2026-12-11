using Malaz.DAL.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Malaz.DAL.Configurations
{
    public class HospitalTypeConfiguration : IEntityTypeConfiguration<HospitalType>
    {
        public void Configure(EntityTypeBuilder<HospitalType> builder)
        {
            builder.ToTable("HospitalTypes");

            builder.HasKey(ht => ht.Id);

            builder.Property(ht => ht.Name)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.HasIndex(ht => ht.Name)
                   .IsUnique();
        }
    }
}
