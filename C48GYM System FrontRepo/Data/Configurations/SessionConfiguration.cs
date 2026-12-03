using C48GYM_System_FrontRepo.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace C48GYM_System_FrontRepo.Data.Configurations
{
    public class SessionConfiguration : IEntityTypeConfiguration<Session>
    {
        public void Configure(EntityTypeBuilder<Session> builder)
        {
            builder.ToTable("Sessions", table =>
            {
                table.HasCheckConstraint("CK_Sessions_Capacity", "[Capacity] BETWEEN 1 AND 25");
                table.HasCheckConstraint("CK_Sessions_Dates", "[EndDate] > [StartDate]");
            });

            builder.HasKey(session => session.Id);

            builder.Property(session => session.Description)
                .HasColumnType("varchar(500)")
                .HasMaxLength(500)
                .IsRequired();

            builder.Property(session => session.Capacity)
                .IsRequired();

            builder.Property(session => session.StartDate)
                .HasColumnType("datetime2");

            builder.Property(session => session.EndDate)
                .HasColumnType("datetime2")
                .IsRequired();

            builder.HasOne(session => session.Trainer)
                .WithMany(trainer => trainer.Sessions)
                .HasForeignKey(session => session.TrainerId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
