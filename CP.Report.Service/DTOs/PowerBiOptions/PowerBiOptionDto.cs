using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CP.Report.Service.DTOs.PowerBiOptions
{
    public class PowerBiOptionDto
    {
        public const string SectionName = "PowerBI";

        public string TenantId { get; set; } = string.Empty;

        public string ClientId { get; set; } = string.Empty;

        public string ClientSecret { get; set; } = string.Empty;

        public Guid WorkspaceId { get; set; }
    }
}
