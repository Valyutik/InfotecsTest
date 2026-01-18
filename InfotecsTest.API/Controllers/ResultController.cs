using InfotecsTest.API.Contracts;
using InfotecsTest.Core.Abstractions;
using InfotecsTest.Core.DTO;
using InfotecsTest.Core.Model;
using Microsoft.AspNetCore.Mvc;

namespace InfotecsTest.API.Controllers;

[ApiController]
[Route("[controller]")]
public class ResultController([FromServices] IResultService resultService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<ResultResponse>>> GetAllResults([FromQuery] ResultFilterRequest request)
    {
        var results = await resultService.GetFilteredResultsAsync(new ResultFilterDto(
            request.Filename,
            request.StartDateFrom,
            request.StartDateTo,
            request.AverageValueFrom,
            request.AverageValueTo,
            request.AverageExecutionTimeFrom,
            request.AverageExecutionTimeTo));
        
        var response = results.Select(result =>
        {
            if (result != null)
                return new ResultResponse(result.Filename, result.DeltaTimeSeconds, result.StartDate,
                    result.AverageExecutionTime,
                    result.AverageValue, result.MedianValue, result.MaxValue, result.MinValue);
            return null;
        }).ToList();
        return Ok(response);  
    }
    
    [HttpGet("{filename}")]
    public async Task<ActionResult<ResultResponse>> GetResult(string filename)
    {
        var result = await resultService.GetResultByFilenameAsync(filename);
        
        if (result == null)
            return NotFound();

        return Ok(new ResultResponse(result.Filename, result.DeltaTimeSeconds, result.StartDate, result.AverageExecutionTime,
            result.AverageValue, result.MedianValue, result.MaxValue, result.MinValue));
    }
    
    [HttpGet("{filename}/last-ten")]
    public async Task<ActionResult<List<ResultResponse>>> GetLastTenResults(string filename)
    {
        var results = await resultService.GetLastTenByFilenameAsync(filename);
    
        if (results.Count == 0)
            return NotFound($"No results found for filename '{filename}'");

        var response = results.Select(result =>
        {
            if (result != null)
                return new ResultResponse(result.Filename, result.DeltaTimeSeconds, result.StartDate,
                    result.AverageExecutionTime,
                    result.AverageValue, result.MedianValue, result.MaxValue, result.MinValue);
            return null;
        }).ToList();
    
        return Ok(response);
    }
    
    [HttpPost]
    public async Task<ActionResult<string>> CreateResult([FromBody] ResultRequest request)
    {
        var (result, error) = Result.Create(request.Filename, request.DeltaTimeSeconds, request.StartDate,
            request.AverageExecutionTime, request.AverageValue, request.MedianValue, request.MaxValue,
            request.MinValue);

        if (string.IsNullOrEmpty(error) && result != null)
        {
            var filename = await resultService.CreateResultAsync(result);
            return Ok(filename);
        }

        return BadRequest(new { error });
    }

    [HttpPut("{filename}")]
    public async Task<ActionResult<string>> UpdateResult(string filename, [FromBody] ResultRequest request)
    {
        var existing = await resultService.GetResultByFilenameAsync(filename);
        if (existing == null)
            return NotFound($"Result with filename '{filename}' not found");
        
        var (result, error) = Result.Create(filename, request.DeltaTimeSeconds, request.StartDate,
            request.AverageExecutionTime, request.AverageValue, request.MedianValue, request.MaxValue,
            request.MinValue);

        if (string.IsNullOrEmpty(error) && result != null)
        {
            var filenameUpdated = await resultService.UpdateResultAsync(filename, result);
            return Ok(filenameUpdated);
        }

        return BadRequest(new { error });
    }

    [HttpDelete("{filename}")]
    public async Task<ActionResult<string>> DeleteResult(string filename)
    {
        var existing = await resultService.GetResultByFilenameAsync(filename);
        if (existing == null)
            return NotFound($"Result with filename '{filename}' not found");
        
        var filenameDeleted = await resultService.DeleteResultAsync(filename);

        return Ok(filenameDeleted);
    }
}