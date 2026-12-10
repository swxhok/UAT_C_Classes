using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Playwright;

namespace UAT_Percy.VisualTests.Helpers;

// ==========================================
// PERCY SNAPSHOT HELPER (Playwright 1.65+ / .NET 10 Compatible)
// ==========================================
// Talks directly to @percy/cli's local HTTP server (default http://localhost:5338):
//   1. GET  /percy/healthcheck  -> checks if 'percy exec' is running
//   2. GET  /percy/dom.js       -> fetches Percy's official DOM serializer script
//   3. Evaluates PercyDOM.serialize() inside Playwright's IPage
//   4. POST /percy/snapshot     -> uploads the DOM snapshot + options to Percy CLI
//
// Why this helper?
//   The NuGet package 'PercyIO.Playwright 1.0.4' was compiled against Microsoft.Playwright 1.43
//   and throws MissingMethodException on ICDPSession.SendAsync with Playwright 1.65+ (.NET 10).
//   Calling @percy/cli's local snapshot endpoint directly works cleanly on every Playwright version!
public static class PercySnapshotHelper
{
    private static readonly HttpClient Http = new() { Timeout = TimeSpan.FromSeconds(30) };
    private static string? _cachedDomJs;
    private static bool? _isPercyRunning;

    private static string PercyServerAddress =>
        Environment.GetEnvironmentVariable("PERCY_SERVER_ADDRESS") ?? "http://localhost:5338";

    public static async Task SnapshotAsync(
        IPage page,
        string name,
        Dictionary<string, object>? options = null)
    {
        if (!await IsPercyRunningAsync())
        {
            return;
        }

        string domJs = await GetPercyDomScriptAsync();

        // Inject Percy's DOM serializer script into the page if not already loaded
        bool hasPercyDom = await page.EvaluateAsync<bool>("() => typeof window.PercyDOM !== 'undefined'");
        if (!hasPercyDom)
        {
            await page.EvaluateAsync(domJs);
        }

        // Serialize the current page DOM snapshot
        JsonElement domSnapshot = await page.EvaluateAsync<JsonElement>("() => window.PercyDOM.serialize()");

        Dictionary<string, object> payload = new()
        {
            ["name"] = name,
            ["url"] = page.Url,
            ["domSnapshot"] = domSnapshot,
            ["clientInfo"] = "uat-playwright-dotnet/1.0",
            ["environmentInfo"] = $"playwright-dotnet/{typeof(IPage).Assembly.GetName().Version}"
        };

        if (options is not null)
        {
            foreach (KeyValuePair<string, object> kvp in options)
            {
                payload[kvp.Key] = kvp.Value;
            }
        }

        string json = JsonSerializer.Serialize(payload);
        using StringContent content = new(json, Encoding.UTF8, "application/json");
        using HttpResponseMessage response = await Http.PostAsync($"{PercyServerAddress}/percy/snapshot", content);

        if (!response.IsSuccessStatusCode)
        {
            string body = await response.Content.ReadAsStringAsync();
            throw new InvalidOperationException(
                $"Percy snapshot '{name}' failed ({(int)response.StatusCode}): {body}");
        }
    }

    private static async Task<bool> IsPercyRunningAsync()
    {
        if (_isPercyRunning.HasValue)
        {
            return _isPercyRunning.Value;
        }

        try
        {
            using HttpResponseMessage response = await Http.GetAsync($"{PercyServerAddress}/percy/healthcheck");
            _isPercyRunning = response.IsSuccessStatusCode;
        }
        catch
        {
            _isPercyRunning = false;
        }

        return _isPercyRunning.Value;
    }

    private static async Task<string> GetPercyDomScriptAsync()
    {
        if (_cachedDomJs is not null)
        {
            return _cachedDomJs;
        }

        _cachedDomJs = await Http.GetStringAsync($"{PercyServerAddress}/percy/dom.js");
        return _cachedDomJs;
    }
}

