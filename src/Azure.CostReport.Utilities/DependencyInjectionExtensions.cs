using Microsoft.Extensions.DependencyInjection;
using Azure.CostReport.Utilities.Contracts;
using Azure.CostReport.Utilities.Services;

namespace Azure.CostReport.Utilities
{
    public static class DependencyInjectionExtensions
    {
        public static IServiceCollection CostReportProcessorService(this IServiceCollection services)
        {
            services.AddScoped<IAzureAPIService, AzureAPIService>();    
            services.AddScoped<IReportGeneratorService, ReportGeneratorService>();
            services.AddScoped<IBlobStorageService,BlobStorageService>();
            services.AddScoped<IUnifiedExcelGenerationService, UnifiedExcelGenerationService>();
            services.AddScoped<IEmailService, EmailService>();

            return services;
        }
    }
}
