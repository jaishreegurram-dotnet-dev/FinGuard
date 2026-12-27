using FinGuard.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace FinGuard.Infra.Persistence
{
     public class FinGuardDbContext : DbContext
    {
        public FinGuardDbContext(DbContextOptions<FinGuardDbContext> options)
            : base(options)
        {
        }

        public DbSet<Transaction> Transactions => Set<Transaction>();
        public DbSet<RiskAssessmentRecord> RiskAssessments => Set<RiskAssessmentRecord>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Transaction>()
                .Property(t => t.Amount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<RiskAssessmentRecord>()
                .HasKey(r => r.TransactionID);

            modelBuilder.Entity<RiskAssessmentRecord>()
                .HasOne(r => r.Transaction)
                .WithOne()
                .HasForeignKey<RiskAssessmentRecord>(r => r.TransactionID);
        }
    }
}