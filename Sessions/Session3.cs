using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

public static class Session3
{
    public static IEndpointRouteBuilder MapSession3(this IEndpointRouteBuilder app)
    {
        app.MapGet("/blocking-thread", () =>
        {
            Thread.Sleep(500);
            return Results.Ok();            
        });

        app.MapGet("/non-blocking-thread", () =>
        {
            Task.Delay(500);
            return Results.Ok();
        });

        app.MapGet("count-threads", () =>
        {
            var count = ThreadPool.ThreadCount;
            var waiting = ThreadPool.PendingWorkItemCount;

            return  Results.Ok(new {count, waiting});
        });

        return app;
    }
}