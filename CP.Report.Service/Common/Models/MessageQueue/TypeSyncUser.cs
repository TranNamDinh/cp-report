using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CP.Report.Service.Common.Models.MessageQueue;

public enum TypeSyncUser
{
    Create = 1,
    Update = 2,
    UpdatePassword = 3,
    Delete = 4
}
