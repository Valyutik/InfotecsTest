using InfotecsTest.DataAccess.Configuration;
using InfotecsTest.DataAccess.Entity;
using Microsoft.EntityFrameworkCore;

namespace InfotecsTest.DataAccess;

public class InfotecsTestDbContext(DbContextOptions<InfotecsTestDbContext> options) : DbContext(options)
{
    public DbSet<DataRecordEntity> DataRecords { get; set; }
    public DbSet<ResultEntity> Results { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfiguration(new DataRecordConfiguration());
        modelBuilder.ApplyConfiguration(new ResultConfiguration());
    }
}