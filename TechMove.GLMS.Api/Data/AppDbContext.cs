using Microsoft.EntityFrameworkCore;
using TechMove.GLMS.Shared.Models;

namespace TechMove.GLMS.Api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Client> Clients => Set<Client>();
        public DbSet<Contract> Contracts => Set<Contract>();
        public DbSet<ServiceRequest> ServiceRequests => Set<ServiceRequest>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Client>(entity =>
            {
                entity.HasKey(c => c.Id);
                entity.Property(c => c.Name).IsRequired().HasMaxLength(100);
                entity.Property(c => c.ContactDetails).IsRequired().HasMaxLength(150);
                entity.Property(c => c.Region).IsRequired().HasMaxLength(100);
            });

            modelBuilder.Entity<Contract>(entity =>
            {
                entity.HasKey(c => c.Id);
                entity.Property(c => c.ServiceLevel).IsRequired().HasMaxLength(50);
                entity.Property(c => c.SignedAgreementPath).HasMaxLength(260);
                entity.Property(c => c.Status).HasConversion<string>();

                entity.HasOne(c => c.Client)
                      .WithMany(cl => cl.Contracts)
                      .HasForeignKey(c => c.ClientId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<ServiceRequest>(entity =>
            {
                entity.HasKey(sr => sr.Id);
                entity.Property(sr => sr.Description).IsRequired().HasMaxLength(250);
                entity.Property(sr => sr.CostUsd).HasColumnType("decimal(18,2)");
                entity.Property(sr => sr.CostZar).HasColumnType("decimal(18,2)");
                entity.Property(sr => sr.Status).HasConversion<string>();

                entity.HasOne(sr => sr.Contract)
                      .WithMany(c => c.ServiceRequests)
                      .HasForeignKey(sr => sr.ContractId)
                      .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}
