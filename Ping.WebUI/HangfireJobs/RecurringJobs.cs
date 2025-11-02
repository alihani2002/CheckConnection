using Hangfire;
using Ping.Application.Services;

namespace Ping.WebUI.HangfireJobs
{
    public static class RecurringJobs
    {
        public static void RegisterJobs()
        {
            // 🔹 Run every minute to check all network connections
            RecurringJob.AddOrUpdate<IPingServices>(
                recurringJobId: "CheckAllConnections",
                methodCall: service => service.CheckAndUpdateAllAsync(),
                cronExpression: Cron.Minutely, // Runs every minute
                options: new RecurringJobOptions
                {
                    TimeZone = TimeZoneInfo.Local,
                    QueueName = "default"
                });

            // 🔸 Example of another job (if needed later)
            // RecurringJob.AddOrUpdate<ISomeOtherService>(
            //     "SomeOtherJob",
            //     service => service.SomeMethod(),
            //     Cron.Daily,
            //     new RecurringJobOptions
            //     {
            //         TimeZone = TimeZoneInfo.Local,
            //         QueueName = "default"
            //     });
        }
    }
}
