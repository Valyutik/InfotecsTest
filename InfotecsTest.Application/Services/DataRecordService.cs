using System.Globalization;
using CsvHelper;
using CsvHelper.Configuration;
using InfotecsTest.Core.Abstractions;
using InfotecsTest.Core.Model;

namespace InfotecsTest.Application.Services;

public class DataRecordService(IDataRecordsRepository dataRecordsRepository) : IDataRecordService
{
    public async Task<List<string>> ImportFromCsvAsync(Stream file)
    {
        var errors = new List<string>();
        using var reader = new StreamReader(file);
        var config = new CsvConfiguration(CultureInfo.InvariantCulture)
        {
            Delimiter = ";",
            HasHeaderRecord = true
        };
        using var csv = new CsvReader(reader, config);

        var records = csv.GetRecords<DataRecordDto>().ToList();
        
        switch (records.Count)
        {
            case 0:
                return ["No records found in CSV file."];
            case > 1000:
                return ["Too many records in CSV file."];
        }

        var validRecords = new List<DataRecord>();
        foreach (var dataRecord in records)
        {
            var (record, error) = DataRecord.Create(dataRecord.Date.ToUniversalTime(), dataRecord.ExecutionTime,
                dataRecord.Value);

            if (string.IsNullOrEmpty(error))
            {
                validRecords.Add(record);
            }
            else
            {
                errors.Add(error);
            }
        }

        if (errors.Count != 0)
            return errors;

        foreach (var record in validRecords)
        {
            await dataRecordsRepository.CreateAsync(record);
        }
        
        return errors;
    }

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