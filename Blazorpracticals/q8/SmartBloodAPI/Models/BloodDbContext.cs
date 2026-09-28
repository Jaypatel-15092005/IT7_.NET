using Microsoft.EntityFrameworkCore;

namespace SmartBloodAPI.Models
{
    public class BloodDbContext : DbContext
    {
        public BloodDbContext(
            DbContextOptions<BloodDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }

        public DbSet<Donor> Donors { get; set; }


        protected override void OnModelCreating(
            ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Users table
            modelBuilder.Entity<User>()
                .HasKey(u => u.UserId);


            // Donors table
            modelBuilder.Entity<Donor>()
                .HasKey(d => d.DonorId);


            // User - Donor relationship
            modelBuilder.Entity<User>()
                .HasOne(u => u.Donor)
                .WithOne(d => d.User)
                .HasForeignKey<Donor>(d => d.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}