using InfotecsTest.DataAccess.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InfotecsTest.DataAccess.Configuration;

public class DataRecordConfiguration : IEntityTypeConfiguration<DataRecordEntity>
{
    public void Configure(EntityTypeBuilder<DataRecordEntity> builder)
    {
        builder.ToTable("Values");
        
        builder.HasKey(x => x.Id);
        
        builder.Property(x => x.Date)
            .IsRequired();
        
        builder.Property(x => x.ExecutionTime)
            .IsRequired();

        builder.Property(x => x.Value)
            .IsRequired();
    }
}