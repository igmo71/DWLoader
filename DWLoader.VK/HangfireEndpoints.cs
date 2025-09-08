using Hangfire;

namespace DWLoader.VK
{
    public static class HangfireEndpoints
    {
        public static IEndpointConventionBuilder MapHangfire(
            this IEndpointRouteBuilder builder)
        {
            var routeGroup = builder.MapGroup("/hf");

            routeGroup.MapGet("/FireAndForgetJob", (HttpContext context) =>
            {
                var jobId = BackgroundJob.Enqueue(() => Console.WriteLine("Welcome user in Fire and Forget Job Demo!"));

                return $"Job ID: {jobId}. Welcome user in Fire and Forget Job Demo!";
            });

            routeGroup.MapGet("/DelayedJob", (HttpContext context) =>
            {
                var jobId = BackgroundJob.Schedule(() => Console.WriteLine("Welcome user in Delayed Job Demo!"), TimeSpan.FromSeconds(60));

                return $"Job ID: {jobId}. Welcome user in Delayed Job Demo!";
            });

            routeGroup.MapGet("/ContinuousJob", (HttpContext context) =>
            {
                var parentjobId = BackgroundJob.Enqueue(() => Console.WriteLine("Welcome user in Fire and Forget Job Demo!"));

                BackgroundJob.ContinueJobWith(parentjobId, () => Console.WriteLine("Welcome Sachchi in Continuos Job Demo!"));

                return "Welcome user in Continuos Job Demo!";
            });

            routeGroup.MapGet("/RecurringJobs", (HttpContext context, int hour, int minute) =>
            {
                RecurringJob.AddOrUpdate("easyjob", () => Console.WriteLine("Welcome user in Recurring Job Demo!"), Cron.Daily(hour, minute));

                return "Welcome user in Recurring Job Demo!";
            });

            return routeGroup;
        }
    }
}
