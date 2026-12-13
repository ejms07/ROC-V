using System;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using ROC.Helpers;

internal static class UpdateCheckerTests
{
    private static async Task Main(string[] args)
    {
        Compare("v2.0.1", "2.0.0", 1);
        Compare("v2.0.0", "2.0.0+commit", 0);
        Compare("v1.9.9", "2.0.0", -1);
        Compare("v2.0.0", "2.0.0-rc.1", 1);
        Compare("2.0.0-rc.10", "2.0.0-rc.2", 1);
        Compare("2.0.0-alpha", "2.0.0-alpha.1", -1);
        Compare("2.0.0-1", "2.0.0-alpha", -1);
        Compare("999999999999999999999.0.0", "2.0.0", 1);
        ExpectInvalid("v2.0");
        ExpectInvalid("2.0.0-01");
        ExpectInvalid("2.0.0+");

        using (var client = Client(HttpStatusCode.OK, "{\"tag_name\":\"v2.1.0\"}"))
        {
            string version = await UpdateChecker.GetLatestVersionAsync(client, CancellationToken.None);
            Assert(version == "v2.1.0", "Release tag was not read.");
        }
        await ExpectError(HttpStatusCode.OK, "{\"tag_name\":\"invalid\"}", typeof(InvalidOperationException));
        await ExpectError(HttpStatusCode.NotFound, "{}", typeof(InvalidOperationException));
        await ExpectError(HttpStatusCode.Forbidden, "{}", typeof(HttpRequestException));
        await ExpectError(HttpStatusCode.OK, "not json", typeof(System.Text.Json.JsonException));
        using (var client = new HttpClient(new FailureHandler()))
        {
            try
            {
                await UpdateChecker.GetLatestVersionAsync(client, CancellationToken.None);
                throw new Exception("Network failure was not surfaced.");
            }
            catch (HttpRequestException) { }
        }
        using (var cancellation = new CancellationTokenSource())
        {
            cancellation.Cancel();
            try
            {
                await UpdateChecker.GetLatestVersionAsync(cancellation.Token);
                throw new Exception("Cancellation was not surfaced.");
            }
            catch (OperationCanceledException) { }
        }
        if (args.Length == 1 && args[0] == "--live")
        {
            string version = await UpdateChecker.GetLatestVersionAsync(CancellationToken.None);
            Console.WriteLine($"Latest GitHub release: {version}");
        }
        Console.WriteLine("Update checker tests passed.");
    }

    private static void Compare(string a, string b, int expected)
    {
        Assert(Math.Sign(UpdateChecker.CompareVersions(a, b)) == expected, $"Unexpected comparison: {a}, {b}");
    }

    private static void ExpectInvalid(string value)
    {
        try
        {
            UpdateChecker.CompareVersions(value, "2.0.0");
            throw new Exception($"Invalid version accepted: {value}");
        }
        catch (InvalidOperationException) { }
    }

    private static async Task ExpectError(HttpStatusCode status, string body, Type expected)
    {
        using (var client = Client(status, body))
        {
            try
            {
                await UpdateChecker.GetLatestVersionAsync(client, CancellationToken.None);
                throw new Exception($"Expected {expected.Name}.");
            }
            catch (Exception ex) when (expected.IsInstanceOfType(ex)) { }
        }
    }

    private static HttpClient Client(HttpStatusCode status, string body) =>
        new HttpClient(new ResponseHandler(status, body));

    private static void Assert(bool condition, string message)
    {
        if (!condition) throw new Exception(message);
    }

    private sealed class ResponseHandler : HttpMessageHandler
    {
        private readonly HttpStatusCode status;
        private readonly string body;

        internal ResponseHandler(HttpStatusCode status, string body)
        {
            this.status = status;
            this.body = body;
        }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken token) =>
            Task.FromResult(new HttpResponseMessage(status) { Content = new StringContent(body) });
    }

    private sealed class FailureHandler : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken token) =>
            Task.FromException<HttpResponseMessage>(new HttpRequestException("Network unavailable"));
    }
}
