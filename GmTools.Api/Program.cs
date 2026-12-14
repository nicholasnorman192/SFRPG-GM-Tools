using GmTools.Api;
using GmTools.Api.Infrastructure;
using GmTools.Application;
using GmTools.Core;
using GmTools.DbInfrastructure;
using GmTools.DbInfrastructure.Database;
using GmTools.Repository;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

builder.AddApplicationServices(
	typeof(GmTools.Core.DependencyInjection).Assembly,
	typeof(GmTools.Repository.DependencyInjection).Assembly);
builder.AddDbInfrastructureServices();
builder.AddRepositoryServices();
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
	await app.InitializeDatabaseAsync();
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
app.RegisterUserRoutes();
app.MapControllers();

app.MapFallbackToFile("index.html");

app.Run();