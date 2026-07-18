using Azure.CostReport.Utilities.Contracts;
using Azure.CostReport.Utilities.Models;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using static Azure.CostReport.Utilities.Utils.APIConstants;

namespace Azure.CostReport.Utilities.Services
{
    public class AzureAPIService : IAzureAPIService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ConfigurationParams _configParams; 

        public AzureAPIService(IHttpClientFactory httpClientFactory, ConfigurationParams configParams) 
        {
            _httpClientFactory = httpClientFactory;
            _configParams = configParams;
        }


        public async Task<string?> GetAzureAccessTokenAsync(string clientId, string clientSecret, string tenantId)
        {
            var client = _httpClientFactory.CreateClient("AzureApi");

            var ClientId = clientId;
            var ClientSecret = clientSecret;
            var TenantId = tenantId;
            var Scope = "https://management.azure.com/.default";

            var url = GetTokenUrl.Replace("{TenantId}", TenantId); ;


            var content = new FormUrlEncodedContent(new[]
            {
            new KeyValuePair<string, string>("client_id", ClientId),
            new KeyValuePair<string, string>("scope", Scope),
            new KeyValuePair<string, string>("client_secret", ClientSecret),
            new KeyValuePair<string, string>("grant_type", "client_credentials"),
            });

            using var request = new HttpRequestMessage(HttpMethod.Post, url) { Content = content };
            request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            using var response = await client.SendAsync(request);

            if (!response.IsSuccessStatusCode)
                return null;

            var json = await response.Content.ReadAsStringAsync();

            using var doc = JsonDocument.Parse(json);

            if (doc.RootElement.TryGetProperty("access_token", out var tokenElement))
                return tokenElement.GetString();

            return null;
        }

        public async Task<List<string>> GetResourceGroupsAsync(string subscriptionId, string token)
        {
            var client = _httpClientFactory.CreateClient("AzureApi");

            var url = GetResourceGroupsUrl.Replace("{SubscriptionId}", subscriptionId);;

            using var req = new HttpRequestMessage(HttpMethod.Get, url);
            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

            using var res = await client.SendAsync(req);
            res.EnsureSuccessStatusCode();

            var json = await res.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(json);

            return doc.RootElement.GetProperty("value")
                .EnumerateArray()
                .Select(e => e.GetProperty("name").GetString()!)
                .Where(n => !string.IsNullOrEmpty(n))
                .ToList();
        }

        public async Task<Dictionary<string, decimal>> GetSubscriptionCostsByResourceGroupAsync(string subscriptionId, string token, string startDate, string endDate)
        {

            
            var client = _httpClientFactory.CreateClient("AzureApi");

            var requestBody = new
            {
                type = "ActualCost",
                timeframe = "Custom",
                timePeriod = new { from = startDate, to = endDate },
                dataset = new
                {
                    granularity = "None",
                    aggregation = new
                    {
                        totalCost = new { name = "PreTaxCost", function = "Sum" }
                    },
                    grouping = new[]
                    {
                        new { type = "Dimension", name = "ResourceGroupName" }
                    }
                }
            };

            var url = GetSubscriptionCostsByResourceGroupAsyncUrl.Replace("{SubscriptionId}", subscriptionId);

            using var req = new HttpRequestMessage(HttpMethod.Post, url)
            {
                Content = JsonContent.Create(requestBody)
            };
            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

            using var res = await client.SendAsync(req);
            res.EnsureSuccessStatusCode();

            var json = await res.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(json);

            var props = doc.RootElement.GetProperty("properties");
            var columns = props.GetProperty("columns");
            var rows = props.GetProperty("rows");

            int rgIndex = -1;
            int costIndex = -1;

            for (int i = 0; i < columns.GetArrayLength(); i++)
            {
                var name = columns[i].GetProperty("name").GetString();

                if (name == "ResourceGroupName") rgIndex = i;
                if (name == "PreTaxCost") costIndex = i;
            }

            var result = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);

            foreach (var row in rows.EnumerateArray())
            {
                var rg = row[rgIndex].GetString();
                var cost = row[costIndex].GetDecimal();

                rg = rg ?? "";  // handle null safely
                result[rg] = cost;

            }

            return result;
        }

        public async Task<decimal?> GetResourceGroupCostAsync(string subscriptionId, string resourceGroupName, string token, string? startDate, string? endDate)
        {

            var client = _httpClientFactory.CreateClient("AzureApi");

            var requestBody = new
            {
                type = "ActualCost",
                timeframe = "Custom",
                timePeriod = new
                {
                    from = startDate,
                    to = endDate
                },
                dataset = new
                {
                    granularity = "None",
                    aggregation = new
                    {
                        totalCost = new { name = "PreTaxCost", function = "Sum" }
                    },
                    grouping = new[] { new { type = "Dimension", name = "ResourceId" } }
                }
            };

            var url = GetCostManagementUrl.Replace("{SubscriptionId}", subscriptionId)
                                          .Replace("{ResourceGroupName}", resourceGroupName);

            using var httpRequest = new HttpRequestMessage(HttpMethod.Post, url)
            {
                Content = JsonContent.Create(requestBody)
            };
            httpRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

            using var response = await client.SendAsync(httpRequest);
            if (!response.IsSuccessStatusCode)
                return null;

            var result = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(result);
            if (doc.RootElement.TryGetProperty("properties", out var properties) &&
                properties.TryGetProperty("rows", out var rows) &&
                rows.ValueKind == JsonValueKind.Array &&
                rows.GetArrayLength() > 0)
            {
                decimal totalCost = 0;
                foreach (var row in rows.EnumerateArray())
                {
                    if (row.GetArrayLength() > 0)
                    {
                        // Handle both number and string types for cost
                        if (row[0].ValueKind == JsonValueKind.Number && row[0].TryGetDouble(out var costDouble))
                        {
                            totalCost += Convert.ToDecimal(costDouble);
                        }
                        else if (row[0].ValueKind == JsonValueKind.String && double.TryParse(row[0].GetString(), out var costStringDouble))
                        {
                            totalCost += Convert.ToDecimal(costStringDouble);
                        }
                    }
                }
                return totalCost;
            }
            return null;
        }
    }
}
