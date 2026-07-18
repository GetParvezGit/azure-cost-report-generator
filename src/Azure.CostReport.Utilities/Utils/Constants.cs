using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Azure.CostReport.Utilities.Utils
{
    public static class FunctionName
    {
        public const string CustomReportGenerator = "CustomReportGenerator";
        public const string ScheduledReportGenerator = "ScheduledReportGenerator";
    }

    public static class APIConstants
    {
        public const string GetTokenUrl = "https://login.microsoftonline.com/{TenantId}/oauth2/v2.0/token";

        public const string GetResourceGroupsUrl = "https://management.azure.com/subscriptions/{SubscriptionId}/resourcegroups?api-version=2021-04-01";

        public const string GetCostManagementUrl = "https://management.azure.com/subscriptions/{SubscriptionId}/resourceGroups/{ResourceGroupName}/providers/Microsoft.CostManagement/query?api-version=2023-03-01";

        public const string GetSubscriptionCostsByResourceGroupAsyncUrl = "https://management.azure.com/subscriptions/{SubscriptionId}/providers/Microsoft.CostManagement/query?api-version=2023-03-01";
    }
}
