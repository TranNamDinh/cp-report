using System.Threading.Channels;
using CP.Report.Job.BackgroundJobs.BackgroundJobWrappers;

namespace CP.Report.Job.BackgroundJobs.BackgroundJobQueues
{
    public class BackgroundJobQueue : IBackgroundJobQueue
    {
        private readonly Channel<BackgroundJobWrapper> _queue = Channel.CreateUnbounded<BackgroundJobWrapper>();

        public async Task EnqueueAsync<TJob, TArgs>(TArgs args)
            where TJob : IBackgroundJob<TArgs>
        {
            var wrapper = new BackgroundJobWrapper
            {
                JobType = typeof(TJob),
                Args = args!
            };

            await _queue.Writer.WriteAsync(wrapper);
        }

        public bool TryDequeue(out BackgroundJobWrapper? job)
        {
            if (_queue.Reader.TryRead(out var item))
            {
                job = item;
                return true;
            }

            job = null;
            return false;
        }
    }
}
