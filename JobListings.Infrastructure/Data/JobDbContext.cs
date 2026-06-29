using JobListings.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace JobListings.Infrastructure.Data
{
    public class JobDbContext : DbContext
    {
        public JobDbContext(DbContextOptions<JobDbContext> options) : base(options)
        {
        }

        public DbSet<Job> Jobs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Job>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Title).IsRequired().HasMaxLength(200);
                entity.Property(e => e.ShortDescription).HasMaxLength(1000);
                entity.Property(e => e.Location).HasMaxLength(100);
                entity.Property(e => e.EmploymentType).HasMaxLength(50);
                entity.Property(e => e.PublishedDate).IsRequired();
                entity.Property(e => e.IsActive).IsRequired().HasDefaultValue(true);
            });
        }
    }
}
