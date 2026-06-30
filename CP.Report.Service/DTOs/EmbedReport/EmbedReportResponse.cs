using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CP.Report.Service.DTOs.EmbedReport
{
    public class EmbedReportResponse
    {
        /// <summary>
        /// Report Id
        /// </summary>
        public Guid ReportId { get; set; }

        /// <summary>
        /// Workspace Id
        /// </summary>
        public Guid WorkspaceId { get; set; }

        /// <summary>
        /// Dataset Id
        /// </summary>
        public Guid DatasetId { get; set; }

        /// <summary>
        /// URL dùng để embed
        /// </summary>
        public string EmbedUrl { get; set; } = string.Empty;

        /// <summary>
        /// Embed Token
        /// </summary>
        public string EmbedToken { get; set; } = string.Empty;

        /// <summary>
        /// Hết hạn Embed Token
        /// </summary>
        public DateTimeOffset Expiration { get; set; }

        /// <summary>
        /// Tên report, dùng để hiển thị trên UI
        /// </summary>
        public string ReportName { get; set; } = string.Empty;

        /// <summary>
        /// Mã report, dùng để phân biệt các report khác nhau
        /// </summary>
        public string ReportCode { get; set; } = string.Empty;
    }
}
