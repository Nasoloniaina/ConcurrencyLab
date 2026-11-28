using System.Collections.Concurrent;

public static class Session1
{
    public static IEndpointRouteBuilder MapSession3(this IEndpointRouteBuilder app)
    {
   
        app.MapGet("/", () => "Hello World!");

        var dictionary  = new Dictionary<string, int>();
        var concurrentDictionnary = new ConcurrentDictionary<string, int>();

        /* Simple integer */
        var counter = 0;

        app.MapGet("/increment", () =>
        {
            //Interlocked.Increment(ref counter);
            counter++;
            return Results.Ok(counter);
        });

        app.MapGet("/increment/{product}", (string product) =>
        {
            var newValue  = concurrentDictionnary.AddOrUpdate(product, 1, (key, currentValue) => currentValue +1 );

            return newValue;

        //dictionary[product] = dictionary.GetValueOrDefault(product) + 1; 
        //return $"{product}:{dictionary[product]}";
        });

        // bombardier http://localhost:5193/increment/e -n 100000 -c 500
        app.MapGet("/count/{product}", (string product) =>
        {
            concurrentDictionnary.TryGetValue(product, out var count);
                return $"{product}:{count}";

            // return $"{product}:{dictionary.GetValueOrDefault(product)}";
        } );

        app.MapGet("/count", () =>  Results.Ok(counter));

        app.MapGet("/reset", () =>  
        {
            Interlocked.Exchange(ref counter, 0);
            Results.Ok(counter);
        });

    
        return app;
    }
}