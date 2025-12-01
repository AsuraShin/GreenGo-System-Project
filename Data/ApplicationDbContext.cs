using Microsoft.EntityFrameworkCore;
using GreenGoBackend.Models;

namespace GreenGoBackend.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // DbSets for all entities
        public DbSet<User> Users { get; set; }
        public DbSet<Location> Locations { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Destination> Destinations { get; set; }
        public DbSet<TopAttraction> TopAttractions { get; set; }
        public DbSet<Bookmark> Bookmarks { get; set; }
        public DbSet<Reservation> Reservations { get; set; }
        public DbSet<ReservationActivity> ReservationActivities { get; set; }
        public DbSet<Availability> Availabilities { get; set; }
        public DbSet<Activity> Activities { get; set; }
        public DbSet<PaymentMethod> PaymentMethods { get; set; }
        public DbSet<Transaction> Transactions { get; set; }
        public DbSet<Receipt> Receipts { get; set; }
        public DbSet<Review> Reviews { get; set; }
        public DbSet<Tip> Tips { get; set; }
        public DbSet<SiteAnalytics> SiteAnalytics { get; set; }
        public DbSet<Feedback> Feedback { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure relationships and constraints here if needed

            // Example: Ensure unique receipt numbers
            modelBuilder.Entity<Receipt>()
                .HasIndex(r => r.ReceiptNumber)
                .IsUnique();

            // Example: Ensure unique usernames and emails
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Username)
                .IsUnique();

            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            // Configure one-to-one relationship between Transaction and Receipt
            modelBuilder.Entity<Transaction>()
                .HasOne(t => t.Receipt)
                .WithOne(r => r.Transaction)
                .HasForeignKey<Receipt>(r => r.TransactionId);

            // Configure one-to-one relationship between Destination and TopAttraction
            modelBuilder.Entity<Destination>()
                .HasOne(d => d.TopAttraction)
                .WithOne(t => t.Destination)
                .HasForeignKey<TopAttraction>(t => t.DestinationId);
        }
    }
}