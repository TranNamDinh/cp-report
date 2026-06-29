using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CP.Report.Job.BackgroundJobs
{
    public interface IBackgroundJob<in TArgs>
    {
        Task ExecuteAsync(TArgs args, CancellationToken cancellationToken = default);
    }
}
