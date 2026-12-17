using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MVC_Assignment.Entities;

namespace MVC_Assignment.Configuration
{
    public class SessionConfiguration : IEntityTypeConfiguration<Session>
    {
        public void Configure(EntityTypeBuilder<Session> builder)
        {
            builder.Property(s => s.CreatedAt)
                .HasDefaultValueSql("GETDATE()");

            builder.ToTable(X =>
            {
                X.HasCheckConstraint("CK_CapacityConstraints", "Capacity between 1 and 25");
                X.HasCheckConstraint("Ck_StartEndDateConstraints", "StartTime < EndTime");
            });

            builder.HasOne(s => s.Trainer)
                .WithMany(t => t.Sessoins)
                .HasForeignKey(s => s.TrainerId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
