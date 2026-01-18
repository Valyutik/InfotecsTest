using InfotecsTest.Core.Abstractions;
using Microsoft.AspNetCore.Mvc;

namespace InfotecsTest.API.Controllers;

[ApiController]
[Route("[controller]")]
public class CsvImportController([FromServices] IImportCsvService importCsvService) : ControllerBase
{
    [HttpPost("upload-csv")]
    public async Task<ActionResult> UploadCsv(IFormFile? file)
    {
        if (file == null || file.Length == 0)
            return BadRequest("No file uploaded.");
        
        if (file.ContentType != "text/csv")
            return BadRequest("Invalid file type. Only CSV files are allowed.");

        await using var stream = file.OpenReadStream();
        var errors = await importCsvService.ImportFromCsvAsync(stream, file.FileName);

        if (errors.Count != 0)
        {
            return BadRequest(new { errors });
        }
        
        return Ok(new { message = "CSV file uploaded successfully." });
    }
}