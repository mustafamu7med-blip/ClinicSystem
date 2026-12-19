using ClinicSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClinicSystem.Context.Configurations
{
    public class DoctorConfiguration : IEntityTypeConfiguration<Doctor>
    {
        public void Configure(EntityTypeBuilder<Doctor> builder)
        {
            builder.Property(D => D.FullName).IsRequired().HasMaxLength(100);

            builder.Property(D => D.Email).IsRequired().HasMaxLength(100);
            builder.HasIndex(D => D.Email).IsUnique();

            builder.Property(D => D.Phone).IsRequired().HasMaxLength(20);
            builder.HasIndex(D => D.Phone).IsUnique();

            builder.Property(D => D.Title).HasConversion<string>().IsRequired();
        }
    }
}
