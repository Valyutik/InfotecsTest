using InfotecsTest.Core.DTO;
using InfotecsTest.Core.Model;

namespace InfotecsTest.Core.Abstractions;

public interface IResultService
{
    Task<List<Result>> GetAllResultsAsync();
    Task<Result?> GetResultByFilenameAsync(string filename);
    Task<List<Result>> GetFilteredResultsAsync(ResultFilterDto filter);
    Task<string> CreateResultAsync(Result result);
    Task<string> UpdateResultAsync(string filename, Result result);
    Task<string> DeleteResultAsync(string filename);
}