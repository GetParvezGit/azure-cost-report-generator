using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Azure.CostReport.Utilities.Contracts
{
    public interface IReportGeneratorService
    {
        Task GenerateReportAsync(string startDate, string endDate);
    }
}
