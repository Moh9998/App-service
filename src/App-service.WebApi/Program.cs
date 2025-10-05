using App_service.Application;
using App_service.Infrastructure;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Hosting;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Controllers
builder.Services.AddControllers( );

//Configure Services 

builder.Services.AddApplication( );
builder.Services.AddInfrastructure(builder.Configuration);




builder.Services.AddOpenApi( );

var app = builder.Build( );

app.MapOpenApi( ); 

app.MapScalarApiReference(options => {
    options.Title = "My API";
    options.Theme = ScalarTheme.Default;
    options.Layout = ScalarLayout.Classic;
}); 

app.UseHttpsRedirection( );
app.UseAuthorization( );

app.MapControllers( );

// Minimal API example
app.MapGet("/health", () => Results.Ok(new { status = "ok" }))
   .WithName("HealthCheck")
   .WithTags("System");

app.Run( );
