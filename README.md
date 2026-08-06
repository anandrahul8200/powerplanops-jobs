# PowerPlantOps - Background Jobs

Windows Service / Console application for scheduled background tasks.
Runs as a Windows Service on JOBSVR01.

## Jobs

| Job | Schedule | Description |
|-----|----------|-------------|
| DailyOperationsCheck | 06:00 daily | Fuel levels, expiring permits, overdue WOs |
| CertificationExpiryNotifier | 07:00 daily | Notifies expiring employee certifications |
| EnvironmentalReadingProcessor | Every 5 min | Processes monitor readings, checks thresholds |
| MaintenanceScheduleGenerator | 00:00 Sunday | Generates recurring PM work orders |
| DataArchiver | 02:00 1st of month | Archives records older than retention period |
| KPICalculator | 23:00 daily | Calculates and stores daily KPI values |
| BudgetAlertChecker | 08:00 Mon-Fri | Checks budget burn rate, sends alerts |
| VendorPerformanceSync | 01:00 1st of month | Calculates monthly vendor scorecards |

## Dependencies

- **PowerPlantOps.Shared** (v2.1.0) ⚠️ OUTDATED — web uses v2.4.1
- **PowerPlantOps Database** — calls stored procedures directly

## Known Issues

- Running on v2.1.0 of shared lib (3 versions behind web app!)
- Some jobs call SPs that have been modified (parameter mismatch risk)
- No proper error handling — fails silently for some jobs
- Logging goes to Windows Event Log (hard to search)
- No health check endpoint — ops team can't tell if it's running

## Deployment

- Deploy: xcopy to `D:\Services\PowerPlantOps.Jobs\` on JOBSVR01
- Restart: `sc stop PowerPlantOpsJobs && sc start PowerPlantOpsJobs`
- Config: `PowerPlantOps.Jobs.exe.config` (hardcoded server name)
