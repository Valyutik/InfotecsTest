namespace InfotecsTest.Core.Abstractions;

public interface IImportCsvService
{
    Task<List<string>> ImportFromCsvAsync(Stream file, string filename);
}