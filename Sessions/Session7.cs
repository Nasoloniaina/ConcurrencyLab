namespace ConcurrencyLab.Sessions;

public static class Session7
{
    public static IEndpointRouteBuilder MapSession7(this IEndpointRouteBuilder app)
    {
        // Ordre inversé : t1 prend A puis B, t2 prend B puis A
        app.MapGet("/deadlock", async () =>
        {
            var verrouA = new object();
            var verrouB = new object();

            var t1 = Task.Run(() =>
            {
                lock (verrouA)
                {
                    Thread.Sleep(100); // laisse le temps à t2 de prendre B
                    lock (verrouB) { }
                }
            });

            var t2 = Task.Run(() =>
            {
                lock (verrouB)
                {
                    Thread.Sleep(100);
                    lock (verrouA) { }
                }
            });

            var travail = Task.WhenAll(t1, t2);
            var premier = await Task.WhenAny(travail, Task.Delay(2000));
            return premier == travail ? "Terminé" : "Deadlock : toujours bloqué après 2 s";
        });

        // Même ordre partout : A puis B
        app.MapGet("/sans-deadlock", async () =>
        {
            var verrouA = new object();
            var verrouB = new object();

            var t1 = Task.Run(() =>
            {
                lock (verrouA) { Thread.Sleep(100); lock (verrouB) { } }
            });

            var t2 = Task.Run(() =>
            {
                lock (verrouA) { Thread.Sleep(100); lock (verrouB) { } }
            });

            var travail = Task.WhenAll(t1, t2);
            var premier = await Task.WhenAny(travail, Task.Delay(2000));
            return premier == travail ? "Terminé" : "Deadlock : toujours bloqué après 2 s";
        });

        var semaphore = new SemaphoreSlim(1, 1);

        app.MapGet("/lock-async", async (CancellationToken ct) =>
        {
            await semaphore.WaitAsync(ct);

            try
            {
                await Task.Delay(2000, ct);
            }
            finally
            {
                semaphore.Release();
            }
        });

        return app;
    }
}