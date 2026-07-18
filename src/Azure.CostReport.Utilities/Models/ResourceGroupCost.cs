using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Azure.CostReport.Utilities.Models
{
    public class ResourceGroupCost
    {
        public string ResourceGroup { get; set; } = string.Empty;
        public decimal Cost { get; set; }
    }
}
