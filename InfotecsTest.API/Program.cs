using InfotecsTest.Application.Services;
using InfotecsTest.Core.Abstractions;
using InfotecsTest.DataAccess;
using InfotecsTest.DataAccess.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<InfotecsTestDbContext>(options =>
{
    options.UseNpgsql(builder.Configuration.GetConnectionString(nameof(InfotecsTestDbContext)));
});

builder.Services.AddScoped<IDataRecordService, DataRecordService>();
builder.Services.AddScoped<IDataRecordsRepository, DataRecordsRepository>();

builder.Services.AddScoped<IImportCsvService, ImportCsvService>();
builder.Services.AddScoped<IResultsRepository, ResultsRepository>();

builder.Services.AddScoped<IResultService, ResultService>();
builder.Services.AddScoped<IResultsRepository, ResultsRepository>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();

app.Run();