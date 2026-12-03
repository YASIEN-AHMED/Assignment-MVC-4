using C48GYM_System_FrontRepo.Models;
using Microsoft.EntityFrameworkCore;

namespace C48GYM_System_FrontRepo.Data
{
    public class GymDbContext : DbContext
    {
        public GymDbContext(DbContextOptions<GymDbContext> options) : base(options)
        {
        }

        public DbSet<Member> Members { get; set; } = default!;
        public DbSet<Trainer> Trainers { get; set; } = default!;
        public DbSet<Plan> Plans { get; set; } = default!;
        public DbSet<Session> Sessions { get; set; } = default!;
        public DbSet<Membership> Memberships { get; set; } = default!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(GymDbContext).Assembly);
        }
    }
}
