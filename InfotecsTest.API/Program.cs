using InfotecsTest.Application.Services;
using InfotecsTest.Core.Abstractions;
using InfotecsTest.DataAccess;
using InfotecsTest.DataAccess.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

builder.Services.AddDbContext<InfotecsTestDbContext>(options =>
{
    options.UseNpgsql(builder.Configuration.GetConnectionString(nameof(InfotecsTestDbContext)));
});

builder.Services.AddScoped<IDataRecordService, DataRecordService>();
builder.Services.AddScoped<IDataRecordsRepository, DataRecordsRepository>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.Run();