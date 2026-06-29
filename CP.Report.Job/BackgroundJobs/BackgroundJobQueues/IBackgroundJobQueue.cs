using CP.Report.Job.BackgroundJobs.BackgroundJobWrappers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CP.Report.Job.BackgroundJobs.BackgroundJobQueues
{
    public interface IBackgroundJobQueue
    {
        Task EnqueueAsync<TJob, TArgs>(TArgs args)
            where TJob : IBackgroundJob<TArgs>;

        bool TryDequeue(out BackgroundJobWrapper? job);
    }
}
