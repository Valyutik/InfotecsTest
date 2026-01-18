using InfotecsTest.API.Contracts;
using InfotecsTest.Core.Abstractions;
using InfotecsTest.Core.Model;
using Microsoft.AspNetCore.Mvc;

namespace InfotecsTest.API.Controllers;

[ApiController]
[Route("[controller]")]
public class DataRecordController([FromServices] IDataRecordService dataRecordService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<DataRecordResponse>>> GetAllDataRecords()
    {
        var records = await dataRecordService.GetAllDataRecordsAsync();
        var response = records.Select(dataRecord =>
            dataRecord != null
                ? new DataRecordResponse(dataRecord.Date, dataRecord.ExecutionTime, dataRecord.Value)
                : null).ToList();
        return Ok(response);
    }

    [HttpPost]
    public async Task<ActionResult<DateTime>> CreateDataRecord([FromBody] DataRecordRequest request)
    {
        var (dataRecord, error) = DataRecord.Create(request.Date, request.ExecutionTime, request.Value);

        if (string.IsNullOrEmpty(error) && dataRecord != null)
        {
            var createdDate = await dataRecordService.CreateDataRecordAsync(dataRecord);
            return Ok(createdDate);
        }

        return BadRequest(new { error });
    }

    [HttpPut("{date:datetime}")]
    public async Task<ActionResult<DateTime>> UpdateDataRecord(DateTime date, [FromBody] DataRecordRequest request)
    {
        var updatedDate = await dataRecordService.UpdateDataRecordAsync(date, request.ExecutionTime, request.Value);
        return Ok(updatedDate);
    }

    [HttpDelete("{date:datetime}")]
    public async Task<ActionResult<DateTime?>> DeleteDataRecord(DateTime date)
    {
        var deletedDate = await dataRecordService.DeleteDataRecordAsync(date);

        return Ok(deletedDate);
    }
}