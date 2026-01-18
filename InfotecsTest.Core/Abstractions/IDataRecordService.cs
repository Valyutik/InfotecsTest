using InfotecsTest.Core.Model;

namespace InfotecsTest.Core.Abstractions;

public interface IDataRecordService
{
    Task<List<string>> ImportFromCsvAsync(Stream file);
    Task<List<DataRecord?>> GetAllDataRecordsAsync();
    Task<DateTime> CreateDataRecordAsync(DataRecord dataRecord);
    Task<DateTime> UpdateDataRecordAsync(DateTime date, int executionTime, double value);
    Task<DateTime?> DeleteDataRecordAsync(DateTime date);
}