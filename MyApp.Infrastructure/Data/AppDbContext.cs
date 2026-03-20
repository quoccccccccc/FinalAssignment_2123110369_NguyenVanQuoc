using Microsoft.EntityFrameworkCore;
using MyApp.Domain.Entities;

namespace MyApp.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        // ===== DbSet =====
        public DbSet<Room> Rooms => Set<Room>();
        public DbSet<Tenant> Tenants => Set<Tenant>();
        public DbSet<Contract> Contracts => Set<Contract>();
        public DbSet<ContractTenant> ContractTenants => Set<ContractTenant>();
        public DbSet<User> Users => Set<User>();
        public DbSet<Role> Roles => Set<Role>();
        public DbSet<Invoice> Invoices => Set<Invoice>();
        public DbSet<UtilityMeter> UtilityMeters => Set<UtilityMeter>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ===== ROOM =====
            modelBuilder.Entity<Room>()
                .HasIndex(r => r.RoomCode)
                .IsUnique();

            modelBuilder.Entity<Room>()
                .Property(r => r.RoomCode)
                .IsRequired()
                .HasMaxLength(20);

            // ===== TENANT =====
            modelBuilder.Entity<Tenant>()
                .HasIndex(t => t.CCCD)
                .IsUnique();

            modelBuilder.Entity<Tenant>()
                .Property(t => t.FullName)
                .IsRequired()
                .HasMaxLength(100);

            // ===== USER =====
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Username)
                .IsUnique();

            modelBuilder.Entity<User>()
                .Property(u => u.Username)
                .IsRequired()
                .HasMaxLength(50);

            // ===== CONTRACT =====
            modelBuilder.Entity<Contract>()
                .HasOne(c => c.Room)
                .WithMany(r => r.Contracts)
                .HasForeignKey(c => c.RoomId)
                .OnDelete(DeleteBehavior.Restrict);

            // ===== CONTRACT - TENANT (N-N) =====
            modelBuilder.Entity<ContractTenant>()
                .HasKey(ct => new { ct.ContractId, ct.TenantId });

            modelBuilder.Entity<ContractTenant>()
                .HasOne(ct => ct.Contract)
                .WithMany(c => c.ContractTenants)
                .HasForeignKey(ct => ct.ContractId);

            modelBuilder.Entity<ContractTenant>()
                .HasOne(ct => ct.Tenant)
                .WithMany(t => t.ContractTenants)
                .HasForeignKey(ct => ct.TenantId);

            // ===== INVOICE =====
            modelBuilder.Entity<Invoice>()
                .HasOne(i => i.Contract)
                .WithMany(c => c.Invoices)
                .HasForeignKey(i => i.ContractId);

            // ===== UTILITY METER =====
            modelBuilder.Entity<UtilityMeter>()
                .HasOne(u => u.Room)
                .WithMany(r => r.UtilityMeters)
                .HasForeignKey(u => u.RoomId);

            modelBuilder.Entity<UtilityMeter>()
                .HasIndex(u => new { u.RoomId, u.Month, u.Year })
                .IsUnique();

            // ===== DECIMAL PRECISION (MONEY) =====
            modelBuilder.Entity<Room>()
                .Property(r => r.Price)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Contract>()
                .Property(c => c.Deposit)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Invoice>()
                .Property(i => i.RoomFee)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Invoice>()
                .Property(i => i.ElectricFee)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Invoice>()
                .Property(i => i.WaterFee)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Invoice>()
    .Property(i => i.CreatedAt)
    .HasDefaultValueSql("GETDATE()");

            modelBuilder.Entity<Invoice>()
                .Property(i => i.Total)
                .HasPrecision(18, 2);

            modelBuilder.Entity<UtilityMeter>()
                .Property(u => u.ElectricPrice)
                .HasPrecision(18, 2);

            modelBuilder.Entity<UtilityMeter>()
                .Property(u => u.WaterPrice)
                .HasPrecision(18, 2);
        }
    }
}
