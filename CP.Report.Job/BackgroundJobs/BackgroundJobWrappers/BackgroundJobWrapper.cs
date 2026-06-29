using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CP.Report.Job.BackgroundJobs.BackgroundJobWrappers
{
    public class BackgroundJobWrapper
    {
        public Type JobType { get; set; } = default!;
        public object Args { get; set; } = default!;
    }
}
