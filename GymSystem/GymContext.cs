using GymSystem.DataSeeding;
using GymSystem.Entites;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace GymSystem
{
    public class GymContext : IdentityDbContext<ApplicationUser>
    {
        public GymContext(DbContextOptions<GymContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }

        

        public DbSet<Member> Members => Set<Member>();
        public DbSet<Trainer> Trainers => Set<Trainer>();
        public DbSet<Plan> Plans => Set<Plan>();
        public DbSet<MemberShip> Memberships => Set<MemberShip>();
        public DbSet<Session> Sessions => Set<Session>();
    }
}
