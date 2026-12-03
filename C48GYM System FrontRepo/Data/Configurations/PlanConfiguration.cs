using C48GYM_System_FrontRepo.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace C48GYM_System_FrontRepo.Data.Configurations
{
    public class PlanConfiguration : IEntityTypeConfiguration<Plan>
    {
        public void Configure(EntityTypeBuilder<Plan> builder)
        {
            builder.ToTable("Plans", table =>
            {
                table.HasCheckConstraint("CK_Plans_DurationDays", "[DurationDays] BETWEEN 1 AND 365");
            });

            builder.HasKey(plan => plan.Id);

            builder.Property(plan => plan.Name)
                .HasColumnType("varchar(100)")
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(plan => plan.Description)
                .HasColumnType("varchar(500)")
                .HasMaxLength(500)
                .IsRequired();

            builder.Property(plan => plan.DurationDays)
                .IsRequired();

            builder.Property(plan => plan.Price)
                .HasPrecision(18, 2);

            builder.Property(plan => plan.IsActive)
                .IsRequired();

            builder.HasMany(plan => plan.Memberships)
                .WithOne(membership => membership.Plan)
                .HasForeignKey(membership => membership.PlanId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
