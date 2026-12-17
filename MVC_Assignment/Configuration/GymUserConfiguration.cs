using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MVC_Assignment.Entities;

namespace MVC_Assignment.Configuration
{
    public class GymUserConfiguration<TUser> : IEntityTypeConfiguration<TUser> where TUser : GymUser
    {
        public void Configure(EntityTypeBuilder<TUser> builder)
        {
            builder.Property(m => m.Name)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(m => m.Email)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(m => m.Phone)
                .IsRequired()
                .HasMaxLength(11);

            builder.Property(m => m.DateOfBirth)
                .IsRequired();

            builder.HasKey(m => m.Id);

            builder.Property(m => m.Gender)
                .IsRequired();

            builder.HasIndex(m => m.Email)
                .IsUnique();

            builder.HasIndex(m => m.Phone)
                .IsUnique();

            builder.ComplexProperty(m => m.Address);

            builder.ToTable(X =>
            {
                X.HasCheckConstraint("CK_EmailConsistency", "Email Like '_%@_%._%'");
                X.HasCheckConstraint("CK_PhoneConsistency", "Phone Like '010%' or Phone Like '011%' or Phone Like '012%' or Phone Like '015%'");
            });
        }
    }
}
