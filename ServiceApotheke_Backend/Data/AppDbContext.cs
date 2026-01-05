using Microsoft.EntityFrameworkCore;
using ServiceApotheke_Backend.Models;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    // Users
    //public DbSet<User> Users { get; set; }

    // Pharmacists
    public DbSet<Pharmacist> Pharmacists { get; set; }

    // Pharmacies
    public DbSet<Pharmacy> Pharmacies { get; set; }

    // Job Posts
    public DbSet<JobPost> JobPosts { get; set; }

    // Job Applications
    public DbSet<JobApplication> JobApplications { get; set; }

    // Shifts
    public DbSet<Shift> Shifts { get; set; }

    // Notifications
    public DbSet<Notification> Notifications { get; set; }

    // Admins
    public DbSet<Admin> Admins { get; set; }

    //protected override void OnModelCreating(ModelBuilder modelBuilder)
    //{
    //    base.OnModelCreating(modelBuilder);

    //    modelBuilder.Entity<User>().HasIndex(u => u.Email).IsUnique();
    //    modelBuilder.Entity<User>().HasIndex(u => u.Phone).IsUnique();

    //    modelBuilder.Entity<Pharmacist>()
    //        .HasOne<User>()
    //        .WithMany()
    //        .HasForeignKey(p => p.UserId)
    //        .OnDelete(DeleteBehavior.Cascade);

    //    modelBuilder.Entity<Pharmacy>()
    //        .HasOne<User>()
    //        .WithMany()
    //        .HasForeignKey(p => p.UserId)
    //        .OnDelete(DeleteBehavior.Cascade);
    //}
}
