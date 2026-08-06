using System;
using System.Configuration;
using System.ServiceProcess;
using System.Threading;
using PowerPlantOps.Jobs.Services;

namespace PowerPlantOps.Jobs
{
    /// <summary>
    /// Main entry point for the PowerPlantOps Background Jobs service.
    /// Runs as a Windows Service in production, console app in development.
    /// 
    /// NOTE: This project references PowerPlantOps.Shared v2.1.0
    /// The web app uses v2.4.1 — there are 3 model changes not reflected here.
    /// This causes issues with:
    /// - Employee.ShiftPattern (new field, not in our version)
    /// - FuelTank.HasTemperatureSensor (new field)
    /// - Budget.VariancePercent (renamed from VariancePct)
    /// </summary>
    class Program
    {
        static void Main(string[] args)
        {
            if (Environment.UserInteractive || (args.Length > 0 && args[0] == "--console"))
            {
                // Run as console app (development mode)
                Console.WriteLine("PowerPlantOps Background Jobs - Console Mode");
                Console.WriteLine("=============================================");
                Console.WriteLine("Starting job scheduler...");
                
                var scheduler = new JobScheduler();
                scheduler.Start();
                
                Console.WriteLine("Press any key to stop...");
                Console.ReadKey();
                
                scheduler.Stop();
            }
            else
            {
                // Run as Windows Service (production)
                ServiceBase[] servicesToRun = new ServiceBase[]
                {
                    new PowerPlantOpsJobService()
                };
                ServiceBase.Run(servicesToRun);
            }
        }
    }
}
