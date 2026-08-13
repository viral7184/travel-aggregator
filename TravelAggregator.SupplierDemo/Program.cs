using System.Net.Http;

var client = new HttpClient();

async Task<string> FetchAsync(string url, CancellationToken ct)
{
    var response = await client.GetAsync(url, ct);
    return await response.Content.ReadAsStringAsync(ct);
}

var cts = new CancellationTokenSource(TimeSpan.FromSeconds(10));

var results = await Task.WhenAll(
    FetchAsync("https://jsonplaceholder.typicode.com/todos/1", cts.Token),
    FetchAsync("https://jsonplaceholder.typicode.com/todos/2", cts.Token)
);

foreach (var result in results)
{
    Console.WriteLine(result);
}