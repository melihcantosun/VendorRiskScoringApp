using Microsoft.EntityFrameworkCore;
using Serilog;
using FluentValidation;
using FluentValidation.AspNetCore;
using VendorRisk.Api.Middleware;
using VendorRisk.Api.Common;
using VendorRisk.Application;
using VendorRisk.Infrastructure;
using VendorRisk.Infrastructure.Persistence;
using VendorRisk.Infrastructure.Persistence.Seed;
using VendorRisk.Domain.Common;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((ctx, services, lc) =>
    lc.ReadFrom.Configuration(ctx.Configuration)
      .ReadFrom.Services(services)
      .Enrich.WithMachineName()
      .Enrich.WithThreadId()
      .Enrich.FromLogContext()
      .Enrich.WithProperty(ApiConstants.ServicePropertyName, ApiConstants.ServiceName)
      .Enrich.WithProperty(ApiConstants.EnvironmentPropertyName, ctx.HostingEnvironment.EnvironmentName));

builder.Services.AddApplication();
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddValidatorsFromAssemblyContaining<CreateVendorCommandValidator>();

builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy
            .SetIsOriginAllowed(origin =>
            {
                if (Uri.TryCreate(origin, UriKind.Absolute, out var uri))
                {
                    return uri.Host.Equals("localhost", StringComparison.OrdinalIgnoreCase);
                }
                return false;
            })
            .AllowAnyHeader()
            .AllowAnyMethod());
});

builder.Services.AddControllers();
builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    var services = scope.ServiceProvider;
    var logger = services.GetRequiredService<ILogger<Program>>();

    try
    {
        var context = services.GetRequiredService<VendorDbContext>();
        context.Database.Migrate();

        var seeder = services.GetRequiredService<DatabaseSeeder>();
        await seeder.SeedAsync();
    }
    catch (Exception ex)
    {
        logger.LogError(ex, ErrorMessages.MigrationOrSeedFailed);
    }
}

app.UseMiddleware<CorrelationIdMiddleware>();
app.UseMiddleware<GlobalExceptionHandlingMiddleware>();


if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}


app.UseSerilogRequestLogging(options =>
{
    options.EnrichDiagnosticContext = (diag, ctx) =>
    {
        diag.Set(ApiConstants.RequestHostProperty, ctx.Request.Host.Value);
        diag.Set(ApiConstants.RequestSchemeProperty, ctx.Request.Scheme);
        diag.Set(ApiConstants.UserAgentProperty, ctx.Request.Headers["User-Agent"].ToString());
    };
});

app.UseHttpsRedirection();

app.UseCors();

app.MapControllers();

app.Run();

public partial class Program { }
