using DmTools.Api;
using DmTools.Application;
using DmTools.Core;
using DmTools.DbInfrastructure;
using DmTools.DbInfrastructure.Database;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.AddServiceDefaults();

builder.AddApplicationServices();
builder.AddDbInfrastructureServices();
builder.AddCoreServices();
builder.AddWebServices();

builder.Services.AddCors(options =>
{
	options.AddPolicy("Angular", policy =>
	{
		policy.WithOrigins("http://localhost:4200")
			  .AllowAnyHeader()
			  .AllowAnyMethod();
	});
});
var app = builder.Build();

if (app.Environment.IsDevelopment())
{
	await app.InitialiseDatabaseAsync();
	app.MapHealthChecks("/health");

	// Only health checks tagged with the "live" tag must pass for app to be considered alive
	app.MapHealthChecks("/alive", new HealthCheckOptions
	{
		Predicate = r => r.Tags.Contains("live")
	});
}
else
{
	app.UseHsts();
}

app.UseHttpsRedirection();
app.UseCors("Angular");
app.UseFileServer();

app.MapOpenApi();

//app.MapEndpoints(typeof(Program).Assembly);
app.MapControllers();

app.MapFallbackToFile("index.html");

app.Run();