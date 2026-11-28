using System.Diagnostics;
using System.Threading.Channels;

namespace ConcurrencyLab.Sessions;

public static class Session6b
{
    public static IEndpointRouteBuilder MapSession6b(this IEndpointRouteBuilder app)
    {
        // Annulé si le client ferme la connexion
        app.MapGet("/long-travail", async (CancellationToken ct, ILogger<Program> logger) =>
        {
            for (var i = 1; i <= 10; i++)
            {
                await Task.Delay(1000, ct);
                logger.LogInformation("long-travail : étape {Etape}/10", i);
            }
            return "Terminé";
        });

        // Annulé si le client ferme la connexion OU après 3 s
        app.MapGet("/avec-timeout", async (CancellationToken ct, ILogger<Program> logger) =>
        {
            using var cts = CancellationTokenSource.CreateLinkedTokenSource(ct);
            cts.CancelAfter(TimeSpan.FromSeconds(3));

            try
            {
                for (var i = 1; i <= 10; i++)
                {
                    await Task.Delay(1000, cts.Token);
                    logger.LogInformation("avec-timeout : étape {Etape}/10", i);
                }
                return Results.Ok("Terminé");
            }
            catch (OperationCanceledException) when (!ct.IsCancellationRequested)
            {
                // Annulé par le timeout, pas par le client
                return Results.Problem("Timeout après 3 s", statusCode: 504);
            }
        });

        app.MapGet("/channel", async (CancellationToken ct, ILogger<Program> logger) =>
        {
            var channel = Channel.CreateUnbounded<int>();
            var sw = Stopwatch.StartNew();

            async Task ProduireAsync()
            {
                for (var i = 1; i <= 10; i++)
                {
                    await channel.Writer.WriteAsync(i, ct); // attend si la file est pleine
                    logger.LogInformation("[{Ms} ms] Produit {I}", sw.ElapsedMilliseconds, i);
                }
                channel.Writer.Complete(); // plus rien à venir
            }

            async Task ConsommerAsync()
            {
                await foreach (var item in channel.Reader.ReadAllAsync(ct))
                {
                    await Task.Delay(500, ct); // traitement lent
                    logger.LogInformation("[{Ms} ms] Consommé {I}", sw.ElapsedMilliseconds, item);
                }
            }

            await Task.WhenAll(ProduireAsync(), ConsommerAsync());
            return new { ms = sw.ElapsedMilliseconds };
        });

        return app;
    }
}