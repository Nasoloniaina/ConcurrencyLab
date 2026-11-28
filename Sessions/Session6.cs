using System.Diagnostics;

namespace ConcurrencyLab.Sessions;

public static class Session6
{
    private static int _enCours;
    private static int _maxObserve;

    private static async Task AppelExterneAsync()
    {
        var actuel = Interlocked.Increment(ref _enCours);
        // Garde la valeur la plus haute vue
        int max;
        do { max = _maxObserve; }
        while (actuel > max && Interlocked.CompareExchange(ref _maxObserve, actuel, max) != max);

        await Task.Delay(500);
        Interlocked.Decrement(ref _enCours);
    }

    public static IEndpointRouteBuilder MapSession6(this IEndpointRouteBuilder app)
    {
        // 20 appels, sans limite
        app.MapGet("/sans-limite", async () =>
        {
            _maxObserve = 0;
            var sw = Stopwatch.StartNew();
            await Task.WhenAll(Enumerable.Range(0, 20).Select(_ => AppelExterneAsync()));
            return new { ms = sw.ElapsedMilliseconds, maxSimultanes = _maxObserve };
        });

        // 20 appels, 3 maximum en même temps
        app.MapGet("/avec-semaphore", async () =>
        {
            _maxObserve = 0;
            var semaphore = new SemaphoreSlim(3);
            var sw = Stopwatch.StartNew();

            await Task.WhenAll(Enumerable.Range(0, 20).Select(async _ =>
            {
                await semaphore.WaitAsync();   // prend une place (attend si aucune n'est libre)
                try { await AppelExterneAsync(); }
                finally { semaphore.Release(); } // rend la place, même en cas d'exception
            }));

            return new { ms = sw.ElapsedMilliseconds, maxSimultanes = _maxObserve };
        });

        return app;
    }
}