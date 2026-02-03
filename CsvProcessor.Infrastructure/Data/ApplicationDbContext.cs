using CsvProcessor.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CsvProcessor.Infrastructure.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; } = null!;
        public DbSet<FileProcessingJob> FileProcessingJobs { get; set; } = null!;
        public DbSet<CsvRecord> CsvRecords { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // User configuration
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.Email).IsUnique();
                entity.Property(e => e.Email).HasMaxLength(256).IsRequired();
                entity.Property(e => e.FirstName).HasMaxLength(100).IsRequired();
                entity.Property(e => e.LastName).HasMaxLength(100).IsRequired();
                entity.Property(e => e.PasswordHash).IsRequired();
            });

            // FileProcessingJob configuration
            modelBuilder.Entity<FileProcessingJob>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.FilePath).HasMaxLength(500).IsRequired();
                entity.Property(e => e.FileName).HasMaxLength(256).IsRequired();
                entity.HasOne(e => e.User)
                    .WithMany(u => u.FileProcessingJobs)
                    .HasForeignKey(e => e.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // CsvRecord configuration
            modelBuilder.Entity<CsvRecord>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.FirstName).HasMaxLength(100);
                entity.Property(e => e.LastName).HasMaxLength(100);
                entity.Property(e => e.Email).HasMaxLength(256);
                entity.Property(e => e.Phone).HasMaxLength(50);
                entity.Property(e => e.Address).HasMaxLength(500);
                entity.Property(e => e.City).HasMaxLength(100);
                entity.Property(e => e.Country).HasMaxLength(100);
                entity.HasOne(e => e.FileProcessingJob)
                    .WithMany(j => j.CsvRecords)
                    .HasForeignKey(e => e.FileProcessingJobId)
                    .OnDelete(DeleteBehavior.Cascade);
                entity.HasIndex(e => e.FileProcessingJobId);
            });
        }
    }
}
