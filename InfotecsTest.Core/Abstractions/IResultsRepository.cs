using InfotecsTest.Core.Model;

namespace InfotecsTest.Core.Abstractions;

public interface IResultsRepository
{
    Task<List<Result>> GetAllAsync();
    Task<Result?> GetByIdAsync(int id);
    Task<int> CreateAsync(Result result);

    Task<int> UpdateAsync(int id, double deltaTimeSeconds, DateTime startDate,
        double averageExecutionTime, double averageValue, double medianValue,
        double maxValue, double minValue);

    Task<int> DeleteAsync(int id);
}