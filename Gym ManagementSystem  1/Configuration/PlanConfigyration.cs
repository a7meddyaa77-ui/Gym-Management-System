using Gym_ManagementSystem__1.Entitys;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gym_ManagementSystem__1.Configuration
{
    public class PlanConfigyration : IEntityTypeConfiguration<Plan>
    {
        public void Configure(EntityTypeBuilder<Plan> builder)
        {
            builder.Property(X => X.CreatedAt)
                .HasDefaultValueSql("getdate()");
            builder.ToTable(TB =>
            {
                TB.HasCheckConstraint("PlanDurationChect", "DurationInDays Between 1 and 365");
            
            
            
            });
                

        }
    }
}
