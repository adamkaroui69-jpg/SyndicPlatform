using Microsoft.EntityFrameworkCore;
using Syndic.Domain.Entities;

namespace Syndic.Infrastructure.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<ApplicationUser> Users => Set<ApplicationUser>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<NewsItem> News => Set<NewsItem>();
    public DbSet<NewsLike> NewsLikes => Set<NewsLike>();
    public DbSet<Notification> Notifications => Set<Notification>();
    public DbSet<Apartment> Apartments => Set<Apartment>();
    public DbSet<Donation> Donations => Set<Donation>();
    public DbSet<Receipt> Receipts => Set<Receipt>();
    public DbSet<MaintenanceIssue> MaintenanceIssues => Set<MaintenanceIssue>();
    public DbSet<VisitorParkingReservation> ParkingReservations => Set<VisitorParkingReservation>();
    public DbSet<PackageDelivery> PackageDeliveries => Set<PackageDelivery>();
    public DbSet<VotingCampaign> VotingCampaigns => Set<VotingCampaign>();
    public DbSet<Vote> Votes => Set<Vote>();
    public DbSet<ChatMessage> ChatMessages => Set<ChatMessage>();
    public DbSet<ResidenceEvent> ResidenceEvents => Set<ResidenceEvent>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        // Add specific entity configurations here
    }
}
