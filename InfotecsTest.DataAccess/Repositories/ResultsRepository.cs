using InfotecsTest.Core.Abstractions;
using InfotecsTest.Core.Model;
using InfotecsTest.DataAccess.Entity;
using Microsoft.EntityFrameworkCore;

namespace InfotecsTest.DataAccess.Repositories;

public class ResultsRepository(InfotecsTestDbContext dbContext) : IResultsRepository
{
    public async Task<List<Result>> GetAllAsync()
    {
        var results = await dbContext.Results.AsNoTracking().ToListAsync();

        var resultModels = results.Select(entity => Result.Create(
            entity.Id,
            entity.DeltaTimeSeconds,
            entity.StartDate,
            entity.AverageExecutionTime,
            entity.AverageValue,
            entity.MedianValue,
            entity.MaxValue,
            entity.MinValue
        )).ToList();

        return resultModels;
    }

    public async Task<Result?> GetByIdAsync(int id)
    {
        var entity = await dbContext.Results
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id);

        if (entity == null)
            return null;

        return Result.Create(
            entity.Id,
            entity.DeltaTimeSeconds,
            entity.StartDate,
            entity.AverageExecutionTime,
            entity.AverageValue,
            entity.MedianValue,
            entity.MaxValue,
            entity.MinValue
        );
    }

    public async Task<int> CreateAsync(Result result)
    {
        var entity = new ResultEntity
        {
            DeltaTimeSeconds = result.DeltaTimeSeconds,
            StartDate = result.StartDate,
            AverageExecutionTime = result.AverageExecutionTime,
            AverageValue = result.AverageValue,
            MedianValue = result.MedianValue,
            MaxValue = result.MaxValue,
            MinValue = result.MinValue
        };

        await dbContext.Results.AddAsync(entity);
        await dbContext.SaveChangesAsync();
        return entity.Id;
    }

    public async Task<int> UpdateAsync(int id, double deltaTimeSeconds, DateTime startDate,
        double averageExecutionTime, double averageValue, double medianValue,
        double maxValue, double minValue)
    {
        await dbContext.Results.Where(x => x.Id == id).ExecuteUpdateAsync(builder => builder
            .SetProperty(entity => entity.DeltaTimeSeconds, deltaTimeSeconds)
            .SetProperty(entity => entity.StartDate, startDate)
            .SetProperty(entity => entity.AverageExecutionTime, averageExecutionTime)
            .SetProperty(entity => entity.AverageValue, averageValue)
            .SetProperty(entity => entity.MedianValue, medianValue)
            .SetProperty(entity => entity.MaxValue, maxValue)
            .SetProperty(entity => entity.MinValue, minValue));

        return id;
    }

    public async Task<int> DeleteAsync(int id)
    {
        await dbContext.Results.Where(x => x.Id == id).ExecuteDeleteAsync();
        return id;
    }
}