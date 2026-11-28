using System.Diagnostics;

public static class Session5
{
    private static async Task<int> AppelExterneAsync()
    {
        await Task.Delay(500);
        return 1;
    }

    private static bool EstPremier(int n)
    {
        if (n < 2) return false;
        for (var i = 2; i * i <= n; i++)
            if (n % i == 0) return false;
        return true;
    }

    public static IEndpointRouteBuilder MapSession5(this IEndpointRouteBuilder app)
    {
        // I/O : 5 appels l'un après l'autre
        app.MapGet("/io-sequentiel", async () =>
        {
            var sw = Stopwatch.StartNew();
            for (var i = 0; i < 5; i++) await AppelExterneAsync();
            return new { ms = sw.ElapsedMilliseconds };
        });

        // I/O : 5 appels lancés en même temps
        app.MapGet("/io-whenall", async () =>
        {
            var sw = Stopwatch.StartNew();
            var taches = Enumerable.Range(0, 5).Select(_ => AppelExterneAsync());
            await Task.WhenAll(taches);
            return new { ms = sw.ElapsedMilliseconds };
        });

        // CPU : compter les nombres premiers, sur 1 cœur
        app.MapGet("/cpu-sequentiel", () =>
        {
            var sw = Stopwatch.StartNew();
            var nb = Enumerable.Range(0, 5_000_000).Count(EstPremier);
            return new { nb, ms = sw.ElapsedMilliseconds };
        });

        // CPU : même calcul, réparti sur tous les cœurs
        app.MapGet("/cpu-parallele", () =>
        {
            var sw = Stopwatch.StartNew();
            var nb = Enumerable.Range(0, 5_000_000).AsParallel().Count(EstPremier);
            return new { nb, ms = sw.ElapsedMilliseconds };
        });

        return app;
    }
}