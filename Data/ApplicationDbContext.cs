using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using BeFitApp.Models;

namespace BeFitApp.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<ExerciseType> ExerciseTypes { get; set; }
        public DbSet<TrainingSession> TrainingSessions { get; set; }
        public DbSet<Exercise> Exercises { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Exercise>()
                .HasOne(e => e.TrainingSession)
                .WithMany(ts => ts.Exercises)
                .HasForeignKey(e => e.TrainingSessionId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Exercise>()
                .HasOne(e => e.ExerciseType)
                .WithMany(et => et.Exercises)
                .HasForeignKey(e => e.ExerciseTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            // Seeding domyślnych typów ćwiczeń
            builder.Entity<ExerciseType>().HasData(
                new ExerciseType { Id = 1, Name = "Wyciskanie na ławce" },
                new ExerciseType { Id = 2, Name = "Przysiad" },
                new ExerciseType { Id = 3, Name = "Martwy ciąg" },
                new ExerciseType { Id = 4, Name = "Podciąganie" },
                new ExerciseType { Id = 5, Name = "Wiosłowanie" },
                new ExerciseType { Id = 6, Name = "Wyciskanie sztangi z głowy" }
            );
        }
    }
}
