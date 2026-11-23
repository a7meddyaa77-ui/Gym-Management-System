using Gym_ManagementSystem__1.Entitys;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gym_ManagementSystem__1.Configuration
{
    public class SessionConfiguration : IEntityTypeConfiguration<Session>
    {
        public void Configure(EntityTypeBuilder<Session> builder)
        {
            builder.Property(X => X.CreatedAt)
                .HasDefaultValueSql("getdate()");

            builder.HasOne(X => X.Tranier)
                .WithMany(X => X.Sessions)
                .OnDelete(DeleteBehavior.Restrict);

            builder.ToTable(T=>
                {
                    T.HasCheckConstraint("SessionCapacityConstraint", "Capacity between 1 and 50");
                    T.HasCheckConstraint("SessionEndDateAfterStartDateConstraint", "[EndDate]>[StartDate]");

                });
        }
    }
}
