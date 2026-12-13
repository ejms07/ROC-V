using System;
using System.Net;
using System.Net.Http;
using System.Reflection;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace ROC.Helpers
{
    internal static class UpdateChecker
    {
        internal const string ReleasesUrl = "https://github.com/ejms07/ROC-V/releases/latest";
        private const string ApiUrl = "https://api.github.com/repos/ejms07/ROC-V/releases/latest";
        private static readonly HttpClient Client = CreateClient();
        private static readonly Regex VersionPattern = new Regex(
            @"^(?:v)?(0|[1-9][0-9]*)\.(0|[1-9][0-9]*)\.(0|[1-9][0-9]*)(?:-((?:0|[1-9][0-9]*|[0-9A-Za-z-]*[A-Za-z-][0-9A-Za-z-]*)(?:\.(?:0|[1-9][0-9]*|[0-9A-Za-z-]*[A-Za-z-][0-9A-Za-z-]*))*))?(?:\+[0-9A-Za-z-]+(?:\.[0-9A-Za-z-]+)*)?$",
            RegexOptions.CultureInvariant);

        private static HttpClient CreateClient()
        {
            var client = new HttpClient { Timeout = TimeSpan.FromSeconds(15) };
            client.DefaultRequestHeaders.UserAgent.ParseAdd("ROC-V-Update-Check");
            client.DefaultRequestHeaders.Accept.ParseAdd("application/vnd.github+json");
            return client;
        }

        internal static string InstalledVersion =>
            Assembly.GetExecutingAssembly().GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion;

        internal static Task<string> GetLatestVersionAsync(CancellationToken cancellationToken) =>
            GetLatestVersionAsync(Client, cancellationToken);

        internal static async Task<string> GetLatestVersionAsync(HttpClient client, CancellationToken cancellationToken)
        {
            using (var response = await client.GetAsync(ApiUrl, cancellationToken))
            {
                if (response.StatusCode == HttpStatusCode.NotFound)
                    throw new InvalidOperationException("No published stable GitHub release was found, or the repository is unavailable.");

                response.EnsureSuccessStatusCode();
                using (var stream = await response.Content.ReadAsStreamAsync(cancellationToken))
                using (var json = await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken))
                {
                    if (!json.RootElement.TryGetProperty("tag_name", out var tag) ||
                        tag.ValueKind != JsonValueKind.String || !VersionPattern.IsMatch(tag.GetString()))
                        throw new InvalidOperationException("GitHub returned an invalid release version.");
                    return tag.GetString();
                }
            }
        }

        internal static int CompareVersions(string left, string right)
        {
            var a = VersionPattern.Match(left ?? "");
            var b = VersionPattern.Match(right ?? "");
            if (!a.Success || !b.Success)
                throw new InvalidOperationException("The installed or release version is not a valid semantic version.");

            for (int i = 1; i <= 3; i++)
            {
                int comparison = CompareNumbers(a.Groups[i].Value, b.Groups[i].Value);
                if (comparison != 0) return comparison;
            }

            string aPre = a.Groups[4].Value;
            string bPre = b.Groups[4].Value;
            if (aPre.Length == 0 || bPre.Length == 0)
                return aPre.Length == bPre.Length ? 0 : (aPre.Length == 0 ? 1 : -1);

            string[] aParts = aPre.Split('.');
            string[] bParts = bPre.Split('.');
            for (int i = 0; i < Math.Min(aParts.Length, bParts.Length); i++)
            {
                bool aNumeric = IsNumeric(aParts[i]);
                bool bNumeric = IsNumeric(bParts[i]);
                int comparison = aNumeric && bNumeric ? CompareNumbers(aParts[i], bParts[i]) :
                    aNumeric != bNumeric ? (aNumeric ? -1 : 1) :
                    string.CompareOrdinal(aParts[i], bParts[i]);
                if (comparison != 0) return comparison;
            }
            return aParts.Length.CompareTo(bParts.Length);
        }

        private static bool IsNumeric(string value)
        {
            foreach (char character in value)
                if (character < '0' || character > '9') return false;
            return true;
        }

        private static int CompareNumbers(string left, string right)
        {
            return left.Length != right.Length ? left.Length.CompareTo(right.Length) :
                string.CompareOrdinal(left, right);
        }
    }
}
