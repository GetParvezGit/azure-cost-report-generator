using Azure.CostReport.Utilities.Contracts;
using Azure.CostReport.Utilities.Models;
using Microsoft.Extensions.Logging;

namespace Azure.CostReport.Utilities.Services
{

    public class ReportGeneratorService : IReportGeneratorService
    {
        private readonly IAzureAPIService _azureAPIService;
        private readonly ConfigurationParams _config;
        private readonly ILogger<ReportGeneratorService> _logger;
        private readonly IUnifiedExcelGenerationService _unifiedExcelGenerationService;
        private readonly IBlobStorageService _blobStorageService;
        private readonly IEmailService _emailService;

        public ReportGeneratorService(IAzureAPIService azureAPIService, ConfigurationParams config, ILogger<ReportGeneratorService> logger, IUnifiedExcelGenerationService unifiedExcelGenerationService, IBlobStorageService blobStorageService, IEmailService emailService)
        {
            _azureAPIService = azureAPIService;
            _config = config;
            _logger = logger;
            _unifiedExcelGenerationService = unifiedExcelGenerationService;
            _blobStorageService = blobStorageService;
            _emailService = emailService;
        }

        public async Task GenerateReportAsync(string startDate, string endDate)
        {
            var testSubscriptionId = _config.TestSubscriptionId;
            var nonprodTenantId = _config.NonprodTenantId;
            var clientId = _config.ClientId;
            var clientSecret = _config.ClientSecret;

            List<ResourceGroupCost> testSubFinalResults = null!;


            // Fetch Test Subscription and Integration Subscription RG costs
            _logger.LogInformation("Fetching Test Subscription RG Cost Results");

            if (testSubscriptionId != null)
            {
                var testSubToken = await _azureAPIService.GetAzureAccessTokenAsync(clientId!, clientSecret!, nonprodTenantId!);

                var getTestSubAllResourceGroups = await _azureAPIService.GetResourceGroupsAsync(testSubscriptionId, testSubToken!);

                var getTestSubCostByResourcegroups = await _azureAPIService.GetSubscriptionCostsByResourceGroupAsync(testSubscriptionId, testSubToken!, startDate, endDate);
                testSubFinalResults = getTestSubAllResourceGroups
                .Select(rg => new ResourceGroupCost
                {
                    ResourceGroup = rg,
                    Cost = getTestSubCostByResourcegroups.TryGetValue(rg, out var cost) ? cost : 0m
                })
                .Concat(getTestSubCostByResourcegroups
                .Where(kvp => !getTestSubAllResourceGroups.Contains(kvp.Key, StringComparer.OrdinalIgnoreCase))
                .Select(kvp => new ResourceGroupCost
                {
                    ResourceGroup = kvp.Key,
                    Cost = kvp.Value
                }))
                .Select(x => new ResourceGroupCost
                {
                    ResourceGroup = NormalizeGroupNameForTestSubRG(x.ResourceGroup),
                    Cost = x.Cost
                })
                .GroupBy(x => x.ResourceGroup, StringComparer.OrdinalIgnoreCase)
                .Select(g => new ResourceGroupCost
                {
                    ResourceGroup = g.Key,
                    Cost = g.Sum(x => x.Cost)
                })
                .OrderBy(x => x.ResourceGroup)
                .ToList();

            }

            _logger.LogInformation("Fetched Test Subscription RG Cost Results Successfully");



            // Generate Excel Report
            _logger.LogInformation("Generating Excel Report");

            var excelBytes = _unifiedExcelGenerationService.GenerateUnifiedExcelBytes(testSubFinalResults, startDate, endDate);

            var fileName = _config.FileName!
                .Replace("{yyyyMMdd}", DateTime.UtcNow.ToString("yyyyMMdd"));

            if (_config.IsBlobRequired)
            {

                var filePath = $"{_config.Directory}/{fileName}";

                // Upload to blob
                _logger.LogInformation("Uploading Excel Report to Blob Storage");
                try
                {
                    await _blobStorageService.UploadFileToBlobStorage(_config.StorageConnectionString, _config.ContainerName!, filePath, excelBytes);
                    
                    _logger.LogInformation("Uploaded Excel Report to Blob Storage Successfully");
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed uploading Excel report to blob storage");
                    throw;
                }
            }


            if(_config.IsEmailRequired)   
            {

                _logger.LogInformation("Sending Excel Report via Email");

                try
                {
                    await _emailService.SendEmailAsync(startDate, endDate, fileName, excelBytes);

                    _logger.LogInformation("Excel Report sent via Email Successfully");
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed sending Excel report via email");
                    throw;
                }

            }



        }

        #region NORMALIZATION LOGIC
        private static string NormalizeGroupNameForTestSubRG(string resourceGroup)
        {
            if (resourceGroup.Contains("$system", StringComparison.OrdinalIgnoreCase) ||
               string.IsNullOrWhiteSpace(resourceGroup))
                return "System and Other Subscription Charges";


            // ================= GENERIC FALLBACK =================
            if (resourceGroup.StartsWith("icc-iaz-rg-", StringComparison.OrdinalIgnoreCase))
            {
                var prefix = "icc-iaz-rg-";
                var remaining = resourceGroup.Substring(prefix.Length);

                var firstDash = remaining.IndexOf('-');

                if (firstDash > 0 && firstDash < remaining.Length - 1)
                {
                    return remaining.Substring(firstDash + 1);
                }
            }


            // ================= FALLBACK =================
            return resourceGroup;
        }

        #endregion
    }
}
