using Microsoft.AspNetCore.Builder;
using Microsoft.Exetensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using TelemetryApi.Repositories;
using Telemetry.Services;


var builder = WebApplicaion.CreateBuilder(args);

builder.Services.AddSingleton<ITelemetryRepository, InMemoryTelemetryRepository>();
builder.Services.AddScoped<ITelemetryService, TelemetryService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExporer();
builder.Services.AddSwaggerGen();

var app = builder.Build();


if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();
