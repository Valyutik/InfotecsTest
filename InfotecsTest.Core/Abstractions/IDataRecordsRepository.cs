using InfotecsTest.Core.Model;

namespace InfotecsTest.Core.Abstractions;

public interface IDataRecordsRepository
{
    Task<List<DataRecord?>> GetAllAsync();
    Task<DateTime> CreateAsync(DataRecord dataRecord);
    Task<DateTime> UpdateAsync(DateTime date, int executionTime, double value);
    Task<DateTime> DeleteAsync(DateTime date);
}