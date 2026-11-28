public static class Session4
{
    public static IEndpointRouteBuilder MapSession4(this IEndpointRouteBuilder app)
    {
        app.MapGet("sync-over-async", () =>
        {
           var result = SimulateExternalCallAsync().Result; 
           return Results.Ok(result);
        });

        app.MapGet("true-async", async (CancellationToken c) =>
        {
           var result = await SimulateExternalCallAsync(c);
           return Results.Ok(result);
        });

        return app;
    }

    private static async Task<int> SimulateExternalCallAsync(CancellationToken token = default)
    {
        await Task.Delay(500, token);
        return 42;
    }
}