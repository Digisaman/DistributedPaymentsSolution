using Microsoft.EntityFrameworkCore;
using Core.Domain.Entities;
using Infrastructure.Persistence.Interceptors;

namespace Infrastructure.Persistence
{
    public class ApplicationDbContext : DbContext
    {
        private readonly SlowQueryInterceptor _slowQueryInterceptor;

        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options,
            SlowQueryInterceptor slowQueryInterceptor) : base(options)
        {
            _slowQueryInterceptor = slowQueryInterceptor;
        }

        public DbSet<PaymentEntity> Payments { get; set; } = null!;

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.AddInterceptors(_slowQueryInterceptor);
            base.OnConfiguring(optionsBuilder);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<PaymentEntity>(entity =>
            {
                entity.ToTable("Payments", "tx");
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.MerchantId);
                entity.Property(e => e.Amount).HasPrecision(18, 2);
                entity.Property(e => e.CreatedAtUtc).HasDefaultValueSql("SYSUTCDATETIME()");
            });
        }
    }
}