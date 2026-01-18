using InfotecsTest.Core.Abstractions;
using InfotecsTest.Core.DTO;
using InfotecsTest.Core.Model;
using InfotecsTest.DataAccess.Entity;
using Microsoft.EntityFrameworkCore;

namespace InfotecsTest.DataAccess.Repositories;

public class ResultsRepository(InfotecsTestDbContext dbContext) : IResultsRepository
{
    public async Task<List<Result?>> GetAllAsync()
    {
        var results = await dbContext.Results.AsNoTracking().ToListAsync();

        var resultModels = results.Select(entity => Result.Create(
            entity.Filename,
            entity.DeltaTimeSeconds,
            entity.StartDate,
            entity.AverageExecutionTime,
            entity.AverageValue,
            entity.MedianValue,
            entity.MaxValue,
            entity.MinValue
        ).Item1).ToList();

        return resultModels;
    }

    public async Task<Result?> GetByFilenameAsync(string filename)
    {
        var entity = await dbContext.Results
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Filename == filename);

        if (entity == null)
            return null;

        return Result.Create(
            entity.Filename,
            entity.DeltaTimeSeconds,
            entity.StartDate,
            entity.AverageExecutionTime,
            entity.AverageValue,
            entity.MedianValue,
            entity.MaxValue,
            entity.MinValue
        ).Item1;
    }
    
    public async Task<List<Result?>> GetFilteredAsync(ResultFilterDto filter)
    {
        var query = dbContext.Results.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter.Filename))
        {
            query = query.Where(x => x.Filename.Contains(filter.Filename));
        }

        if (filter.StartDateFrom.HasValue)
        {
            query = query.Where(x => x.StartDate >= filter.StartDateFrom.Value);
        }
        if (filter.StartDateTo.HasValue)
        {
            query = query.Where(x => x.StartDate <= filter.StartDateTo.Value);
        }

        if (filter.AverageValueFrom.HasValue)
        {
            query = query.Where(x => x.AverageValue >= filter.AverageValueFrom.Value);
        }
        if (filter.AverageValueTo.HasValue)
        {
            query = query.Where(x => x.AverageValue <= filter.AverageValueTo.Value);
        }

        if (filter.AverageExecutionTimeFrom.HasValue)
        {
            query = query.Where(x => x.AverageExecutionTime >= filter.AverageExecutionTimeFrom.Value);
        }
        if (filter.AverageExecutionTimeTo.HasValue)
        {
            query = query.Where(x => x.AverageExecutionTime <= filter.AverageExecutionTimeTo.Value);
        }

        var results = await query.ToListAsync();

        var resultModels = results.Select(entity => Result.Create(
            entity.Filename,
            entity.DeltaTimeSeconds,
            entity.StartDate,
            entity.AverageExecutionTime,
            entity.AverageValue,
            entity.MedianValue,
            entity.MaxValue,
            entity.MinValue
        ).Item1).ToList();

        return resultModels;
    }
    
    public async Task<List<Result?>> GetLastTenByFilenameAsync(string filename)
    {
        var results = await dbContext.Results
            .AsNoTracking()
            .Where(x => x.Filename == filename)
            .OrderByDescending(x => x.StartDate)
            .Take(10)
            .ToListAsync();

        var resultModels = results.Select(entity => Result.Create(
            entity.Filename,
            entity.DeltaTimeSeconds,
            entity.StartDate,
            entity.AverageExecutionTime,
            entity.AverageValue,
            entity.MedianValue,
            entity.MaxValue,
            entity.MinValue
        ).Item1).ToList();

        return resultModels;
    }

    public async Task<string> CreateAsync(Result result)
    {
        var entity = new ResultEntity
        {
            Filename = result.Filename,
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
        return entity.Filename;
    }

    public async Task<string> UpdateAsync(string filename, double deltaTimeSeconds, DateTime startDate,
        double averageExecutionTime, double averageValue, double medianValue,
        double maxValue, double minValue)
    {
        await dbContext.Results.Where(x => x.Filename == filename).ExecuteUpdateAsync(builder => builder
            .SetProperty(entity => entity.DeltaTimeSeconds, deltaTimeSeconds)
            .SetProperty(entity => entity.StartDate, startDate)
            .SetProperty(entity => entity.AverageExecutionTime, averageExecutionTime)
            .SetProperty(entity => entity.AverageValue, averageValue)
            .SetProperty(entity => entity.MedianValue, medianValue)
            .SetProperty(entity => entity.MaxValue, maxValue)
            .SetProperty(entity => entity.MinValue, minValue));

        return filename;
    }

    public async Task<string> DeleteAsync(string filename)
    {
        await dbContext.Results.Where(x => x.Filename == filename).ExecuteDeleteAsync();
        return filename;
    }
}