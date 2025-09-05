using Microsoft.EntityFrameworkCore;
using s29264_egzamin.Models;

namespace s29264_egzamin.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Patient> Patients => Set<Patient>();
        public DbSet<Doctor> Doctors => Set<Doctor>();
        public DbSet<Visit> Visits => Set<Visit>();
        public DbSet<Schedule> Schedules => Set<Schedule>();

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Patient>(e =>
            {
                e.HasKey(x => x.IdPatient);
                e.Property(x => x.FirstName).IsRequired().HasMaxLength(100);
                e.Property(x => x.LastName).IsRequired().HasMaxLength(100);
            });

            modelBuilder.Entity<Doctor>(e =>
            {
                e.HasKey(x => x.IdDoctor);
                e.Property(x => x.FirstName).IsRequired().HasMaxLength(100);
                e.Property(x => x.LastName).IsRequired().HasMaxLength(100);
                e.Property(x => x.PricePerVisit).HasPrecision(18, 2);
            });

            modelBuilder.Entity<Visit>(e =>
            {
                e.HasKey(x => x.IdVisit);
                e.Property(x => x.Price).HasPrecision(18, 2);
                e.HasOne(v => v.Patient)
                    .WithMany(p => p.Visits)
                    .HasForeignKey(v => v.PatientId)
                    .OnDelete(DeleteBehavior.Cascade);
                e.HasOne(v => v.Doctor)
                    .WithMany(d => d.Visits)
                    .HasForeignKey(v => v.DoctorId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Schedule>(e =>
            {
                e.HasKey(x => x.IdSchedule);
                e.HasOne(s => s.Doctor)
                    .WithMany(d => d.Schedules)
                    .HasForeignKey(s => s.IdDoctor)
                    .OnDelete(DeleteBehavior.Cascade);
            });

        }

    }
}
