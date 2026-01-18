using InfotecsTest.Core.DTO;
using InfotecsTest.Core.Model;

namespace InfotecsTest.Core.Abstractions;

public interface IResultsRepository
{
    Task<List<Result?>> GetAllAsync();
    Task<Result?> GetByFilenameAsync(string filename);
    Task<List<Result?>> GetFilteredAsync(ResultFilterDto filter);
    Task<List<Result?>> GetLastTenByFilenameAsync(string filename);
    Task<string> CreateAsync(Result result);

    Task<string> UpdateAsync(string filename, double deltaTimeSeconds, DateTime startDate,
        double averageExecutionTime, double averageValue, double medianValue,
        double maxValue, double minValue);

    Task<string> DeleteAsync(string filename);
}