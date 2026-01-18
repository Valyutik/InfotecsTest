using InfotecsTest.DataAccess.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InfotecsTest.DataAccess.Configuration;

public class ResultConfiguration : IEntityTypeConfiguration<ResultEntity>
{
    public void Configure(EntityTypeBuilder<ResultEntity> builder)
    {
        builder.ToTable("Results");
        
        builder.HasKey(x => x.Id);
        
        builder.Property(x => x.Filename).HasMaxLength(255);
        builder.HasIndex(x => x.Filename);

        builder.Property(x => x.DeltaTimeSeconds)
            .IsRequired();

        builder.Property(x => x.StartDate)
            .IsRequired();

        builder.Property(x => x.AverageExecutionTime)
            .IsRequired();

        builder.Property(x => x.AverageValue)
            .IsRequired();

        builder.Property(x => x.MedianValue)
            .IsRequired();

        builder.Property(x => x.MaxValue)
            .IsRequired();

        builder.Property(x => x.MinValue)
            .IsRequired();
    }
}