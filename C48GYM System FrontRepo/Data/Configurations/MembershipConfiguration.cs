using C48GYM_System_FrontRepo.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace C48GYM_System_FrontRepo.Data.Configurations
{
    public class MembershipConfiguration : IEntityTypeConfiguration<Membership>
    {
        public void Configure(EntityTypeBuilder<Membership> builder)
        {
            builder.ToTable("Memberships");
            builder.HasKey(membership => membership.Id);

            builder.Property(membership => membership.StartDate)
                .HasDefaultValueSql("GETDATE()");

            builder.Property(membership => membership.EndDate)
                .IsRequired();

            builder.HasOne(membership => membership.Member)
                .WithMany(member => member.Memberships)
                .HasForeignKey(membership => membership.MemberId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(membership => membership.Plan)
                .WithMany(plan => plan.Memberships)
                .HasForeignKey(membership => membership.PlanId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
