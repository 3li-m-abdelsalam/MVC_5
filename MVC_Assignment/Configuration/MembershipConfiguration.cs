using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MVC_Assignment.Entities;

namespace MVC_Assignment.Configuration
{
    public class MembershipConfiguration : IEntityTypeConfiguration<Membership>
    {
        public void Configure(EntityTypeBuilder<Membership> builder)
        {
            builder.Property(m => m.CreatedAt)
                .HasDefaultValueSql("GETDATE()");

            builder.HasOne(m => m.Member)
                .WithMany(mem => mem.Memberships)
                .HasForeignKey(m => m.MemberId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(m => m.Plan)
                .WithMany(p => p.Memberships)
                .HasForeignKey(m => m.PlanId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }

}
