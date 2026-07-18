using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Azure.Functions.Worker.Builder;
using Azure.CostReport.Utilities;
using Azure.CostReport.Utilities.Models;
using Microsoft.Azure.Functions.Worker;

var builder = FunctionsApplication.CreateBuilder(args);

IConfiguration config = BuildConfiguration(builder.Environment.ContentRootPath);

static IConfiguration BuildConfiguration(string contentRootPath)
{
    var config = new ConfigurationBuilder()
        .SetBasePath(contentRootPath)
        .AddJsonFile("local.settings.json", optional: true, reloadOnChange: true)
        .AddEnvironmentVariables()
        .Build();

    return config;
}

var functionAppName = Environment.GetEnvironmentVariable("FUNCTION_APP_NAME");

builder.ConfigureFunctionsWebApplication();

builder.Services.AddSingleton(sp =>
{
    return new ConfigurationParams
    {

        TestSubscriptionId = config.GetValue<string>("TestSubscriptionId") ?? string.Empty,

        NonprodTenantId = config.GetValue<string>("NonprodTenantId") ?? string.Empty,

        ClientId = config.GetValue<string>("ClientId") ?? string.Empty,
        ClientSecret = config.GetValue<string>("ClientSecret") ?? string.Empty,

        StorageConnectionString = config.GetValue<string>("StorageConnectionString") ?? string.Empty,
        ContainerName = config.GetValue<string>("ContainerName") ?? string.Empty,
        Directory = config.GetValue<string>("Directory") ?? string.Empty,
        FileName = config.GetValue<string>("FileName") ?? string.Empty,

        IsBlobRequired = config.GetValue<bool>("IsBlobRequired"),
        IsEmailRequired = config.GetValue<bool>("IsEmailRequired"),

        FromEmail = config.GetValue<string>("FromEmail") ?? string.Empty,
        ToEmails = config.GetValue<string>("ToEmails") ?? string.Empty,
        CcEmails = config.GetValue<string>("CcEmails") ?? string.Empty,

        SmtpHost = config.GetValue<string>("SmtpHost") ?? string.Empty,
        SmtpPort = config.GetValue<int>("SmtpPort"),
        SmtpUsername = config.GetValue<string>("SmtpUsername") ?? string.Empty,
        SmtpPassword = config.GetValue<string>("SmtpPassword") ?? string.Empty,
        EnableSsl = config.GetValue<bool>("EnableSsl")

    };
});

builder.Services.AddHttpClient();

builder.Services.CostReportProcessorService();

builder.Services
    .AddApplicationInsightsTelemetryWorkerService()
    .ConfigureFunctionsApplicationInsights();

builder.Build().Run();

