using Gym_ManagementSystem__1.Entitys;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gym_ManagementSystem__1.Configuration
{
    public class MemberConfiguration:GymUserConfigurations<Member>,IEntityTypeConfiguration<Member>
    {
        public void Configure(EntityTypeBuilder<Member> builder)
        {
            builder.Property(X => X.CreatedAt)
                .HasColumnName("joinDate")
                .HasDefaultValueSql("getdate()");
            base.Configure(builder);


        }
    }
}
