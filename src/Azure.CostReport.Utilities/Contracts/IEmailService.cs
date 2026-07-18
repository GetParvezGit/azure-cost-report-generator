using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Azure.CostReport.Utilities.Contracts
{
    public interface IEmailService
    {
        Task SendEmailAsync(string startDate, string endDate, string? fileName, byte[]? fileContents);
    }
}
