using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Azure.CostReport.Utilities.Contracts
{
    public interface IAzureAPIService
    {
        Task<string?> GetAzureAccessTokenAsync(string clientId, string clientSecret, string tenantId);
        Task<List<string>> GetResourceGroupsAsync(string subscriptionId, string token);
        Task<Dictionary<string, decimal>> GetSubscriptionCostsByResourceGroupAsync(string subscriptionId, string token, string startDate, string endDate);
        Task<decimal?> GetResourceGroupCostAsync(string subscriptionId, string resourceGroupName, string token, string? startDate, string? endDate);
    }
}
