using InfotecsTest.Core.Abstractions;
using InfotecsTest.Core.Model;

namespace InfotecsTest.Application.Services;

public class DataRecordService(IDataRecordsRepository dataRecordsRepository) : IDataRecordService
{
    public async Task<List<DataRecord?>> GetAllDataRecordsAsync()
    {
        return await dataRecordsRepository.GetAllAsync();
    }

    public async Task<DateTime> CreateDataRecordAsync(DataRecord dataRecord)
    {
        return await dataRecordsRepository.CreateAsync(dataRecord);
    }

    public async Task<DateTime> UpdateDataRecordAsync(DateTime date, int executionTime, double value)
    {
        return await dataRecordsRepository.UpdateAsync(date, executionTime, value);
    }

    public async Task<DateTime?> DeleteDataRecordAsync(DateTime date)
    {
        return await dataRecordsRepository.DeleteAsync(date);
    }
}