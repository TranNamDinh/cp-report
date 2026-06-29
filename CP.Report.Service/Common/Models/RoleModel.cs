using CP.Report.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CP.Report.Service.Common.Models
{
    public class RoleModel
    {
        public int Id { get; set; }

        public string RoleCode { get; set; } = null!;

        public string RoleName { get; set; } = null!;

        public string? Description { get; set; }

        public DateTime CreatedOn { get; set; }

        public DateTime? ModifiedOn { get; set; }

        public int UserCreatedId { get; set; }

        public int? UserModifiedId { get; set; }

        public int RecordStatus { get; set; }

        public bool IsActive { get; set; }

        public List<int> RolePermissions { get; set; } = new List<int>();
    }
}
