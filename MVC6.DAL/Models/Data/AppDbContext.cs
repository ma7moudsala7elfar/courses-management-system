using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
namespace MVC6.DAL.Models.Data
{
    public class AppDbContext : DbContext

    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<Course> Courses => Set<Course>();
        public DbSet<Session> Sessions => Set<Session>();
        public DbSet<Instructor> Instructors => Set<Instructor>();
        public DbSet<Grade> Grades => Set<Grade>();
        public DbSet<User> Users => Set<User>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Instructor>()
                .HasData(
                new Instructor
                {
                    Id = 1,
                    FirstName = "Ahmed",
                    LastName = "Mohamed",
                    Email = "ahmedmohamed33@gmail.com",
                    Specialization = Specialization.Backend_Developer,
                },
                new Instructor
                {
                    Id = 2,
                    FirstName = "Aseel",
                    LastName = "Ahmed",
                    Email = "aseelahmed44@gmail.com",
                    Specialization = Specialization.Frontend_Developer,
                },
                 new Instructor
                 {
                     Id = 3,
                     FirstName = "Tasneem",
                     LastName = "Hassan",
                     Email = "TasneemHassan99@gmail.com",
                     Specialization = Specialization.Ai_Engineer,
                 },
                new Instructor
                {
                    Id = 4,
                    FirstName = "Ramy",
                    LastName = "Ashraf",
                    Email = "ramyashraf55@gmail.com",
                    Specialization = Specialization.Devops_Engineer,
                },
              
                new Instructor
                {
                  Id = 5,
                  FirstName = "Omar",
                  LastName = "Ashraf",
                  Email = "Omarashraf55@gmail.com",
                  Specialization = Specialization.Mobile_Developer,
                },
                  new Instructor
                  {
                      Id = 6,
                      FirstName = "Mohamed",
                      LastName = "Hamed",
                      Email = "mohamedhamed65@gmail.com",
                      Specialization = Specialization.GraficDesigner,
                  },
                new Instructor
                {
                    Id = 7,
                    FirstName = "Hala",
                    LastName = "Ayman",
                    Email = "HalaAyman5@gmail.com",
                    Specialization = Specialization.UIUX_Designer,
                },
                new Instructor
                {
                    Id = 8,
                    FirstName = "Mahmoud",
                    LastName = "Kamal",
                    Email = "MahmoudKamal@gmail.com",
                    Specialization = Specialization.Marketing_Specialist,
                }

                );
            modelBuilder.Entity<User>()
               .HasIndex(u => u.Email)
               .IsUnique();

            modelBuilder.Entity<Grade>()
                .HasIndex(g => new { g.SessionId, g.TraineeId })
                .IsUnique();

            modelBuilder.Entity<Grade>()
                .HasOne(g => g.Session)
                .WithMany()
                .HasForeignKey(g => g.SessionId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Grade>()
                .HasOne(g => g.Trainee)
                .WithMany()
                .HasForeignKey(g => g.TraineeId)
                .OnDelete(DeleteBehavior.Cascade);

        }
    }
}
