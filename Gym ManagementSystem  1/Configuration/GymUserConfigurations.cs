using Gym_ManagementSystem__1.Entitys;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gym_ManagementSystem__1.Configuration
{
    public class GymUserConfigurations<T> : Microsoft.EntityFrameworkCore.IEntityTypeConfiguration<T> where T : GymUser
    {
        public void Configure(EntityTypeBuilder<T> builder)
        {
            builder.Property(X => X.Name)
                .HasColumnType("varchar")
                .HasMaxLength(50);
            builder.Property(X => X.Phone)
             .HasColumnType("varchar")
             .HasMaxLength(11);

            builder.ComplexProperty(X => X.Address);
            builder.HasIndex(E => E.Email).IsUnique();
            builder.HasIndex(E => E.Phone).IsUnique();
            builder.ToTable(T =>
            {
                T.HasCheckConstraint("GymUser_EmailCheck", "Email LIKE '%@%.%'");
                T.HasCheckConstraint("GymUser_PhoneCheck", "Phone LIKE '01%' AND LEN(Phone)=11");
                });

        }
    }
}
