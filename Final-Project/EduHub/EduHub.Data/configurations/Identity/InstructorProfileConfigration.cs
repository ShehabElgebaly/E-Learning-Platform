using EduHub.Data.Entities.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EduHub.Data.Configurations.Identity
{
    public class InstructorProfileConfiguration
        : IEntityTypeConfiguration<InstructorProfile>
    {
        public void Configure(EntityTypeBuilder<InstructorProfile> builder)
        {
            builder.ToTable("InstructorProfiles");

            builder.HasKey(i => i.Id);

            builder.Property(i => i.UserId)
                .IsRequired()
                .HasMaxLength(450);

            builder.Property(i => i.FirstName)
                .HasMaxLength(100);

            builder.Property(i => i.LastName)
                .HasMaxLength(100);

            builder.Property(i => i.ProfilePictureUrl)
                .HasMaxLength(500);

            builder.Property(i => i.Bio)
                .HasMaxLength(2000);

            builder.Property(i => i.Expertise)
                .HasMaxLength(500);

            builder.Property(i => i.CreatedAt)
                .IsRequired();

            builder.HasIndex(i => i.UserId)
                .IsUnique();

            builder.HasOne<IdentityUser>()
                .WithOne()
                .HasForeignKey<InstructorProfile>(i => i.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}