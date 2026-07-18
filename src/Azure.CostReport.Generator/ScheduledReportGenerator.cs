using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using System;
using Azure.CostReport.Utilities.Contracts;
using Azure.CostReport.Utilities.Utils;

namespace Azure.CostReport.Generator
{

    public class ScheduledReportGenerator
    {
        private readonly ILogger _logger;
        private readonly IReportGeneratorService _reportGeneratorService;

        public ScheduledReportGenerator(ILoggerFactory loggerFactory, IReportGeneratorService reportGeneratorService)
        {
            _logger = loggerFactory.CreateLogger<ScheduledReportGenerator>();
            _reportGeneratorService = reportGeneratorService;
        }

        [Function(FunctionName.ScheduledReportGenerator)]
        public async Task<IActionResult> RunAsyncAccount([TimerTrigger("%ScheduleTimer%"
            #if DEBUG
            ,RunOnStartup=true
            #endif
            )]TimerInfo myTimer, ILogger log)
        {
            _logger.LogInformation("Azure Cost Report Excel Generation started.");


            try
            {

                // Get previous month date range
                var today = DateTime.UtcNow;

                var firstDayOfCurrentMonth = new DateTime(today.Year, today.Month, 1);
                var firstDayOfPreviousMonth = firstDayOfCurrentMonth.AddMonths(-1);
                var lastDayOfPreviousMonth = firstDayOfCurrentMonth.AddDays(-1);

                var startDate = firstDayOfPreviousMonth.ToString("yyyy-MM-dd");
                var endDate = lastDayOfPreviousMonth.ToString("yyyy-MM-dd");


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
