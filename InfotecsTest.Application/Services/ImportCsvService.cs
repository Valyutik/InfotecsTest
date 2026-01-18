using System.Globalization;
using CsvHelper;
using CsvHelper.Configuration;
using InfotecsTest.Core.Abstractions;
using InfotecsTest.Core.Model;
using InfotecsTest.DataAccess;

namespace InfotecsTest.Application.Services;

public class ImportCsvService(IDataRecordsRepository dataRecordsRepository, IResultsRepository resultsRepository, InfotecsTestDbContext dbContext)
    : IImportCsvService
{
    public async Task<List<string>> ImportFromCsvAsync(Stream file, string filename)
    {
        var transaction = await dbContext.Database.BeginTransactionAsync();

        try
        {
            var (validRecords, errors) = ReadAndValidateCsvAsync(file);

            if (errors.Count != 0)
                return errors;

            await SaveDataRecordsAsync(validRecords);

            var resultMetrics = CalculateResultMetrics(validRecords);

            await SaveOrUpdateResultAsync(filename, resultMetrics);

            await transaction.CommitAsync();

            return errors;
        }
        catch (Exception e)
        {
            await transaction.RollbackAsync();
 
            throw new Exception($"Error during import: {e.Message}", e);
        }
    }

    private (List<DataRecord> validRecords, List<string> errors) ReadAndValidateCsvAsync(Stream file)
    {
        var errors = new List<string>();
        var validRecords = new List<DataRecord>();

        using var reader = new StreamReader(file);
        var config = new CsvConfiguration(CultureInfo.InvariantCulture)
        {
            Delimiter = ";",
            HasHeaderRecord = true,
            MissingFieldFound = null,
            BadDataFound = context =>
            {
                errors.Add($"Invalid data at row {context.Field}: {context.RawRecord}");
            }
        };
        using var csv = new CsvReader(reader, config);

        var records = csv.GetRecords<DataRecordDto>().ToList();

        switch (records.Count)
        {
            case 0:
                errors.Add("No records found in CSV file.");
                return (validRecords, errors);
            case > 10000:
                errors.Add("Too many records in CSV file.");
                return (validRecords, errors);
        }

        foreach (var dataRecord in records)
        {
            var (record, error) = DataRecord.Create(
                dataRecord.Date.ToUniversalTime(),
                dataRecord.ExecutionTime,
                dataRecord.Value);

            if (string.IsNullOrEmpty(error))
            {
                if (record != null)
                    validRecords.Add(record);
            }
            else
            {
                errors.Add(error);
            }
        }

        return (validRecords, errors);
    }

    private async Task SaveDataRecordsAsync(List<DataRecord> records)
    {
        foreach (var record in records)
        {
            await dataRecordsRepository.CreateAsync(record);
        }
    }

    private ResultMetrics CalculateResultMetrics(List<DataRecord> records)
    {
        var dates = records.Select(r => r.Date).ToList();
        var executionTimes = records.Select(r => r.ExecutionTime).ToList();
        var values = records.Select(r => r.Value).ToList();

        var minDate = dates.Min();
        var maxDate = dates.Max();

        var metrics = new ResultMetrics(
            DeltaTimeSeconds: (maxDate - minDate).TotalSeconds,
            StartDate: minDate,
            AverageExecutionTime: executionTimes.Average(),
            AverageValue: values.Average(),
            MedianValue: CalculateMedian(values),
            MaxValue: values.Max(),
            MinValue: values.Min());
        return metrics;
    }

    private static double CalculateMedian(List<double> values)
    {
        var sortedValues = values.OrderBy(x => x).ToList();
        var count = sortedValues.Count;

        if (count % 2 == 0)
        {
            return (sortedValues[count / 2 - 1] + sortedValues[count / 2]) / 2.0;
        }

        return sortedValues[count / 2];
    }

    private async Task SaveOrUpdateResultAsync(string filename, ResultMetrics metrics)
    {
        var existingResult = await resultsRepository.GetByFilenameAsync(filename);

        if (existingResult != null)
        {
            await resultsRepository.UpdateAsync(
                filename,
                metrics.DeltaTimeSeconds,
                metrics.StartDate,
                metrics.AverageExecutionTime,
                metrics.AverageValue,
                metrics.MedianValue,
                metrics.MaxValue,
                metrics.MinValue);
        }
        else
        {
            var result = Result.Create(
                filename,
                metrics.DeltaTimeSeconds,
                metrics.StartDate,
                metrics.AverageExecutionTime,
                metrics.AverageValue,
                metrics.MedianValue,
                metrics.MaxValue,
                metrics.MinValue);

            if (result.Item1 != null)
                await resultsRepository.CreateAsync(result.Item1);
        }
    }

    private record ResultMetrics(
        double DeltaTimeSeconds,
        DateTime StartDate,
        double AverageExecutionTime,
        double AverageValue,
        double MedianValue,
        double MaxValue,
        double MinValue);
}