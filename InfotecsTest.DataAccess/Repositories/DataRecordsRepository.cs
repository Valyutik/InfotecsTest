using InfotecsTest.Core.Abstractions;
using InfotecsTest.Core.Model;
using InfotecsTest.DataAccess.Entity;
using Microsoft.EntityFrameworkCore;

namespace InfotecsTest.DataAccess.Repositories;

public class DataRecordsRepository(InfotecsTestDbContext dbContext) : IDataRecordsRepository
{
    public async Task<List<DataRecord?>> GetAllAsync()
    {
        var results = await dbContext.DataRecords.AsNoTracking().ToListAsync();

        var dataRecord = results.Select(entity => DataRecord.Create(entity.Date, entity.ExecutionTime, entity.Value).Item1).ToList();

        return dataRecord;
    }

    public async Task<DateTime> CreateAsync(DataRecord dataRecord)
    {
        var entity = new DataRecordEntity{
            Date = dataRecord.Date,
            ExecutionTime = dataRecord.ExecutionTime,
            Value = dataRecord.Value
        };
        
        await dbContext.DataRecords.AddAsync(entity);
        await dbContext.SaveChangesAsync();
        return entity.Date;
    }

    public async Task<DateTime> UpdateAsync(DateTime date, int executionTime, double value)
    {
        await dbContext.DataRecords.Where(x => x.Date == date).ExecuteUpdateAsync(builder => builder
            .SetProperty(entity => entity.Date, entity => date)
            .SetProperty(entity => entity.ExecutionTime, entity => executionTime)
            .SetProperty(entity => entity.Value, entity => value));

        return date;
    }

    public async Task<DateTime> DeleteAsync(DateTime date)
    {
        await dbContext.DataRecords.Where(x => x.Date == date).ExecuteDeleteAsync();
        return date;
    }
}