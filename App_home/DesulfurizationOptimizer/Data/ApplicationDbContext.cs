using DesulfurizationOptimizer.Models;
using Microsoft.EntityFrameworkCore;

namespace DesulfurizationOptimizer.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    public DbSet<CalculationRecord> CalculationRecords => Set<CalculationRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CalculationRecord>().ToTable("calculation_records");
        modelBuilder.Entity<CalculationRecord>().HasKey(x => x.Id);
    }
}
