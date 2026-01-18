using InfotecsTest.Core.Abstractions;
using InfotecsTest.Core.DTO;
using InfotecsTest.Core.Model;

namespace InfotecsTest.Application.Services;

public class ResultService(IResultsRepository resultsRepository) : IResultService
{
    public async Task<List<Result?>> GetAllResultsAsync()
    {
        return await resultsRepository.GetAllAsync();
    }

    public async Task<Result?> GetResultByFilenameAsync(string filename)
    {
        return await resultsRepository.GetByFilenameAsync(filename);
    }

    public async Task<List<Result?>> GetFilteredResultsAsync(ResultFilterDto filter)
    {
        return await resultsRepository.GetFilteredAsync(filter);
    }
    
    public async Task<List<Result?>> GetLastTenByFilenameAsync(string filename)
    {
        return await resultsRepository.GetLastTenByFilenameAsync(filename);
    }

    public async Task<string> CreateResultAsync(Result result)
    {
        return await resultsRepository.CreateAsync(result);
    }

    public async Task<string> UpdateResultAsync(string filename, Result result)
    {
        return await resultsRepository.UpdateAsync(filename, result.DeltaTimeSeconds, result.StartDate,
            result.AverageExecutionTime, result.AverageValue, result.MedianValue,
            result.MaxValue, result.MinValue);
    }

    public async Task<string> DeleteResultAsync(string filename)
    {
        return await resultsRepository.DeleteAsync(filename);
    }
}