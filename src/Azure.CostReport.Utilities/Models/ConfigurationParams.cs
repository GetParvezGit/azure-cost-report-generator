using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Azure.CostReport.Utilities.Models
{
    public class ConfigurationParams
    {
        public string? TestSubscriptionId { get; set; }

        public string? NonprodTenantId { get; set; }

        public string? ClientId { get; set; }
        public string? ClientSecret { get; set; }

        public string? StorageConnectionString { get; set; }
        public string? ContainerName { get; set; }
        public string? Directory { get; set; }
        public string? FileName { get; set; }

        public bool IsBlobRequired { get; set; }
        public bool IsEmailRequired { get; set; }

        public string? FromEmail { get; set; }
        public string? ToEmails { get; set; }
        public string? CcEmails { get; set; }

        public string? SmtpHost { get; set; }
        public int SmtpPort { get; set; }
        public string? SmtpUsername { get; set; }
        public string? SmtpPassword { get; set; }
        public bool EnableSsl { get; set; }
    }
}
