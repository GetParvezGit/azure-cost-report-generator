using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using Azure.CostReport.Utilities.Contracts;
using Azure.CostReport.Utilities.Utils;

namespace Azure.CostReport.Generator
{

    public class CustomReportGenerator
    {

        private readonly ILogger<CustomReportGenerator> _logger;
        private readonly IReportGeneratorService _reportGeneratorService;

        public CustomReportGenerator(ILogger<CustomReportGenerator> logger, IReportGeneratorService reportGeneratorService)
        {
            _logger = logger;
            _reportGeneratorService = reportGeneratorService;
        }

        [Function(FunctionName.CustomReportGenerator)]
        public async Task<IActionResult> Run([HttpTrigger(AuthorizationLevel.Function, "get", "post")] HttpRequest req)
        {
            _logger.LogInformation("Azure Cost Report Excel Generation started.");

            try
            {

                var startDate = req.Headers["StartDate"].ToString();
                var endDate = req.Headers["EndDate"].ToString();

                if (string.IsNullOrWhiteSpace(startDate) || string.IsNullOrWhiteSpace(endDate))
                {
                    return new BadRequestObjectResult("StartDate, EndDate are required.");
                }

                await _reportGeneratorService.GenerateReportAsync(startDate, endDate);

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while generating the cost report.");
                return new StatusCodeResult(StatusCodes.Status500InternalServerError);
            }


            return new OkObjectResult("Excel Report Generated Successfully");
        }
    }
}