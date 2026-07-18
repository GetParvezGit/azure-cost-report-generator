using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Azure.CostReport.Utilities.Models;

namespace Azure.CostReport.Utilities.Contracts
{
    public interface IUnifiedExcelGenerationService
    {
        
        byte[] GenerateUnifiedExcelBytes(List<ResourceGroupCost> testsub, string startDate, string endDate);
    }
}
