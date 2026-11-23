using Gym_ManagementSystem__1.Entitys;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace Gym_ManagementSystem__1.Configuration
{
    public class TrainerConfigurations:GymUserConfigurations<Tranier>, Microsoft.EntityFrameworkCore.IEntityTypeConfiguration<Tranier>
    {
        public new void Configure(EntityTypeBuilder<Tranier> builder)
        {
            builder.Property (X => X.CreatedAt)
                .HasColumnType("datetime")
                .HasDefaultValueSql("getdate()");

            base.Configure(builder);

        }
    }
}
