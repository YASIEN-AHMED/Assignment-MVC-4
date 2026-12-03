using C48GYM_System_FrontRepo.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace C48GYM_System_FrontRepo.Data.Configurations
{
    public class TrainerConfiguration : IEntityTypeConfiguration<Trainer>
    {
        public void Configure(EntityTypeBuilder<Trainer> builder)
        {
            builder.ToTable("Trainers");
            builder.HasKey(trainer => trainer.Id);

            builder.Property(trainer => trainer.Name)
                .HasColumnType("varchar(50)")
                .HasMaxLength(50)
                .IsRequired();

            builder.Property(trainer => trainer.Email)
                .HasColumnType("varchar(100)")
                .HasMaxLength(100)
                .IsRequired();

            builder.HasIndex(trainer => trainer.Email).IsUnique();

            builder.Property(trainer => trainer.Phone)
                .HasColumnType("varchar(11)")
                .HasMaxLength(11)
                .IsRequired();

            builder.HasIndex(trainer => trainer.Phone).IsUnique();

            builder.Property(trainer => trainer.DateOfBirth)
                .HasColumnType("date");

            builder.Property(trainer => trainer.Gender)
                .HasConversion<string>()
                .HasMaxLength(10)
                .IsRequired();

            builder.Property(trainer => trainer.HireDate)
                .HasDefaultValueSql("GETDATE()");

            builder.Property(trainer => trainer.Speciality)
                .HasConversion<string>()
                .HasMaxLength(50)
                .IsRequired();

            builder.OwnsOne(trainer => trainer.Address, address =>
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

            builder.HasMany(trainer => trainer.Sessions)
                .WithOne(session => session.Trainer)
                .HasForeignKey(session => session.TrainerId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
