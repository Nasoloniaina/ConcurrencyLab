
using Npgsql;

public static class PostgresInitializer
{
    public static IEndpointRouteBuilder AddPostgresTesterApi(this IEndpointRouteBuilder app)
    {
        app.MapGet("/d3/db", async (IConfiguration config) =>
        {
            await using var conn = new NpgsqlConnection(config.GetConnectionString("Postgres"));
            await conn.OpenAsync();
            await using var cmd = new NpgsqlCommand("SELECT version()", conn);
            return await cmd.ExecuteScalarAsync();
        });
        return app;
    }
}
