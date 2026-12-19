using Microsoft.EntityFrameworkCore;
using MVC_2.Entities;
using System.Numerics;
using System.Reflection;
namespace MVC_2
{
    public class GymDBContext:DbContext
    {
        public GymDBContext(DbContextOptions<GymDBContext> options) : base(options)
        {

        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=.;Database=GymDB;Trusted_Connection=True;TrustServerCertificate=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
            modelBuilder.Entity<Trainer>().OwnsOne(x => x.Address);
            modelBuilder.Entity<Member>().OwnsOne(x => x.Address);
        }
        public DbSet<Trainer> Trainers { get; set; }
        public DbSet<Session> Sessions { get; set; }
        public DbSet<Member> Members { get; set; }
        public DbSet<MemberShip> MemberShips { get; set; }
        public DbSet<Plan> Plans { get; set; }


    }
}
