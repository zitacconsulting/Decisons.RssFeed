using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using CodeHollow.FeedReader;
using DecisionsFramework.Utilities.Data;

namespace Decisions.RssFeed.Steps;

internal static class FeedHelper
{
    private const string UserAgent = "Decisions.RssFeed/1.0 (+https://decisions.com)";

    private static readonly Regex HtmlEntityRegex = new(
        @"&(?!amp;|lt;|gt;|quot;|apos;|#)([a-zA-Z][a-zA-Z0-9]*);",
        RegexOptions.Compiled);

    private static readonly Regex EncodingRegex = new(
        @"encoding\s*=\s*[""']([^""']+)[""']",
        RegexOptions.Compiled);

    internal static Feed Read(string url, int timeoutSeconds, bool ignoreSslErrors)
    {
        // Delegate to the Decisions-managed HttpClient pool (SocketsHttpHandler,
        // 120 s connection lifetime). Timeout is applied per-call via CancellationToken
        // so different step instances share the same pooled client regardless of their
        // configured timeout value.
        var client = HttpClients.GetHttpClient(
            HttpClientAuthType.Normal,
            ignoreCertErrors: ignoreSslErrors);

        var request = new HttpRequestMessage(HttpMethod.Get, url);
        request.Headers.UserAgent.ParseAdd(UserAgent);

        using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(timeoutSeconds));
        var response = client.SendAsync(request, cts.Token).GetAwaiter().GetResult();
        response.EnsureSuccessStatusCode();

        byte[] bytes = response.Content.ReadAsByteArrayAsync().GetAwaiter().GetResult();
        string content = DecodeContent(bytes);
        string sanitized = SanitizeEntities(content);

        return FeedReader.ReadFromString(sanitized);
    }

    // Detects encoding from BOM or XML prolog before decoding, falling back to UTF-8.
    private static string DecodeContent(byte[] bytes)
    {
        if (bytes.Length >= 3 && bytes[0] == 0xEF && bytes[1] == 0xBB && bytes[2] == 0xBF)
            return Encoding.UTF8.GetString(bytes, 3, bytes.Length - 3);
        if (bytes.Length >= 2 && bytes[0] == 0xFF && bytes[1] == 0xFE)
            return Encoding.Unicode.GetString(bytes, 2, bytes.Length - 2);
        if (bytes.Length >= 2 && bytes[0] == 0xFE && bytes[1] == 0xFF)
            return Encoding.BigEndianUnicode.GetString(bytes, 2, bytes.Length - 2);

        string ascii = Encoding.ASCII.GetString(bytes, 0, Math.Min(200, bytes.Length));
        var match = EncodingRegex.Match(ascii);
        if (match.Success)
        {
            try { return Encoding.GetEncoding(match.Groups[1].Value).GetString(bytes); }
            catch { }
        }

        return Encoding.UTF8.GetString(bytes);
    }

    // Replaces named HTML entities (e.g. &nbsp;) with numeric XML character references
    // so XDocument.Parse does not reject feeds that embed HTML entities in their content.
    // Unknown entities that WebUtility cannot decode are stripped rather than left in place.
    private static string SanitizeEntities(string content)
    {
        return HtmlEntityRegex.Replace(content, match =>
        {
            string decoded = WebUtility.HtmlDecode(match.Value);
            if (decoded == match.Value)
                return string.Empty; // unknown entity — strip it

            var sb = new StringBuilder();
            foreach (char c in decoded)
                sb.Append($"&#{(int)c};");
            return sb.ToString();
        });
    }
}
