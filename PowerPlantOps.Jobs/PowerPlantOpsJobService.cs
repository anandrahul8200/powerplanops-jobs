using System;
using System.ServiceProcess;
using System.Threading;
using PowerPlantOps.Jobs.Services;

namespace PowerPlantOps.Jobs
{
    /// <summary>
    /// Windows Service wrapper for the job scheduler.
    /// </summary>
    public class PowerPlantOpsJobService : ServiceBase
    {
        private JobScheduler _scheduler;
        private Thread _workerThread;

        public PowerPlantOpsJobService()
        {
            ServiceName = "PowerPlantOpsJobs";
            CanStop = true;
            CanPauseAndContinue = false;
            AutoLog = true;
        }

        protected override void OnStart(string[] args)
        {
            _scheduler = new JobScheduler();
            _workerThread = new Thread(() => _scheduler.Start());
            _workerThread.IsBackground = true;
            _workerThread.Start();
            
            EventLog.WriteEntry("PowerPlantOps Jobs service started.");
        }

        protected override void OnStop()
        {
            _scheduler?.Stop();
            _workerThread?.Join(TimeSpan.FromSeconds(30));
            
            EventLog.WriteEntry("PowerPlantOps Jobs service stopped.");
        }
    }
}
