using C48GYM_System_FrontRepo.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace C48GYM_System_FrontRepo.Data.Configurations
{
    public class MemberConfiguration : IEntityTypeConfiguration<Member>
    {
        public void Configure(EntityTypeBuilder<Member> builder)
        {
            builder.ToTable("Members");
            builder.HasKey(member => member.Id);

            builder.Property(member => member.Name)
                .HasColumnType("varchar(50)")
                .HasMaxLength(50)
                .IsRequired();

            builder.Property(member => member.Email)
                .HasColumnType("varchar(100)")
                .HasMaxLength(100)
                .IsRequired();

            builder.HasIndex(member => member.Email).IsUnique();

            builder.Property(member => member.Phone)
                .HasColumnType("varchar(11)")
                .HasMaxLength(11)
                .IsRequired();

            builder.HasIndex(member => member.Phone).IsUnique();

            builder.Property(member => member.DateOfBirth)
                .HasColumnType("date");

            builder.Property(member => member.Gender)
                .HasConversion<string>()
                .HasMaxLength(10)
                .IsRequired();

            builder.Property(member => member.JoinDate)
                .HasDefaultValueSql("GETDATE()");

            builder.Property(member => member.Photo)
                .HasMaxLength(200);

            builder.OwnsOne(member => member.Address, address =>
            {
                address.Property(item => item.Building)
                    .HasColumnName("Building")
                    .HasColumnType("varchar(50)")
                    .HasMaxLength(50)
                    .IsRequired();

                address.Property(item => item.Street)
                    .HasColumnName("Street")
                    .HasColumnType("varchar(100)")
                    .HasMaxLength(100)
                    .IsRequired();

                address.Property(item => item.City)
                    .HasColumnName("City")
                    .HasColumnType("varchar(50)")
                    .HasMaxLength(50)
                    .IsRequired();
            });

            builder.HasMany(member => member.Memberships)
                .WithOne(membership => membership.Member)
                .HasForeignKey(membership => membership.MemberId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
