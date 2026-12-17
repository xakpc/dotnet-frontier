// Checks every project listed in the README: is it alive, and is it still before 1.0?
// Usage: dotnet run scripts/check-projects.cs -- [README path] [report path]
// Needs the GitHub CLI, signed in or with GH_TOKEN set.
using System.Diagnostics;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

const int QuietAfterDays = 180;
string[] notProjects = ["Contents", "Graduated", "What belongs here?", "Contributing", "About", "License"];

var readme = args.Length > 0 ? args[0] : "README.md";
var reportPath = args.Length > 1 ? args[1] : null;

var entries = new List<(string Name, string? Url)>();
var section = "";
foreach (var line in File.ReadAllLines(readme))
{
    if (line.StartsWith("## ")) section = line[3..].Trim();
    if (!line.StartsWith("| ") || notProjects.Contains(section)) continue;
    var cell = line.Split('|')[1].Trim();
    if (cell == "Project") continue;
    var link = Regex.Match(cell, @"^\[(.+)\]\((.+)\)$");
    entries.Add(link.Success ? (link.Groups[1].Value, link.Groups[2].Value) : (cell, null));
}
if (entries.Count == 0) throw new InvalidOperationException($"No projects found in {readme}.");

var results = await Task.WhenAll(entries.Select(e => Check(e.Name, e.Url)));
var problems = results.Where(r => r.Problem is not null).ToList();

var report = new StringBuilder();
if (problems.Count > 0)
{
    report.AppendLine("## Needs attention\n");
    foreach (var p in problems) report.AppendLine($"- **{p.Name}**: {p.Problem}");
    report.AppendLine();
}
report.AppendLine("## All projects\n\n| Project | Version | Last change |\n|---|---|---|");
foreach (var r in results.OrderBy(r => r.Changed ?? DateTimeOffset.MinValue))
    report.AppendLine($"| {(r.Url is null ? r.Name : $"[{r.Name}]({r.Url})")} | {r.Version} | {r.Changed?.ToString("yyyy-MM-dd") ?? "unknown"} |");

Console.Write(report);
if (reportPath is not null) File.WriteAllText(reportPath, report.ToString());
if (Environment.GetEnvironmentVariable("GITHUB_OUTPUT") is { Length: > 0 } output)
    File.AppendAllText(output, $"attention={(problems.Count > 0 ? "true" : "false")}\n");

static async Task<Result> Check(string name, string? url)
{
    if (url is null) return new(name, url, "not public yet", null, null);

    // Work inside a larger repository is tracked by its issue.
    if (Regex.Match(url, @"^https://github\.com/([^/]+/[^/]+)/issues/(\d+)$") is { Success: true } issue)
    {
        if (await Api($"repos/{issue.Groups[1].Value}/issues/{issue.Groups[2].Value}") is not { } i)
            return new(name, url, "", null, "the tracking issue is gone.");
        var closed = i.GetProperty("state").GetString() == "closed";
        return new(name, url, "tracking issue", i.GetProperty("updated_at").GetDateTimeOffset(),
            closed ? "the tracking issue is closed. It may have shipped." : null);
    }

    if (Regex.Match(url, @"^https://github\.com/([^/]+/[^/]+?)/?$") is not { Success: true } match)
        return new(name, url, "not on GitHub", null, "not on GitHub, so check it by hand.");

    var slug = match.Groups[1].Value;
    if (await Api($"repos/{slug}") is not { } repo)
        return new(name, url, "", null, "the repository is gone or private.");

    var fullName = repo.GetProperty("full_name").GetString()!;
    var commits = Api($"repos/{fullName}/commits?per_page=1");
    var releases = await Api($"repos/{fullName}/releases?per_page=100");
    var versions = Versions(releases, "tag_name").ToList();
    // A fork inherits its parent's tags, so only trust tags on original repositories.
    if (versions.Count == 0 && !repo.GetProperty("fork").GetBoolean())
        versions = Versions(await Api($"repos/{fullName}/tags?per_page=100"), "name").ToList();

    var newest = versions.OrderByDescending(v => v.Number).FirstOrDefault();
    var stable = versions.Where(v => !v.Preview && v.Number.Major >= 1).OrderByDescending(v => v.Number).FirstOrDefault();
    var changed = (await commits)?.EnumerateArray().Select(c => (DateTimeOffset?)c.GetProperty("commit")
        .GetProperty("committer").GetProperty("date").GetDateTimeOffset()).FirstOrDefault();

    var found = new List<string>();
    if (!fullName.Equals(slug, StringComparison.OrdinalIgnoreCase)) found.Add($"moved to {fullName}.");
    if (repo.GetProperty("archived").GetBoolean()) found.Add("the repository is archived.");
    if (stable.Tag is not null) found.Add($"reached 1.0 (`{stable.Tag}`). Move it to Graduated.");
    if (changed is null) found.Add("no commits found.");
    else if (DateTimeOffset.UtcNow - changed > TimeSpan.FromDays(QuietAfterDays))
        found.Add($"no commits since {changed:yyyy-MM-dd}.");

    return new(name, url, newest.Tag ?? "no release", changed,
        found.Count > 0 ? string.Join(" Also: ", found) : null);
}

static IEnumerable<(Version Number, bool Preview, string Tag)> Versions(JsonElement? list, string property)
{
    if (list is null) yield break;
    foreach (var item in list.Value.EnumerateArray())
    {
        var tag = item.GetProperty(property).GetString()!;
        var m = Regex.Match(tag, @"(?<![\d.])(\d{1,6}\.\d{1,6}(?:\.\d{1,6})?)(-?)");
        if (!m.Success) m = Regex.Match(tag, @"^v?(\d{1,6})()$");
        if (!m.Success) continue;
        var number = m.Groups[1].Value;
        var preview = m.Groups[2].Value == "-" || (item.TryGetProperty("prerelease", out var p) && p.GetBoolean());
        yield return (Version.Parse(number.Contains('.') ? number : number + ".0"), preview, tag);
    }
}

// Returns null when GitHub says 404. Any other failure stops the run, so an outage never looks like a dead project.
static async Task<JsonElement?> Api(string path)
{
    var start = new ProcessStartInfo("gh") { RedirectStandardOutput = true, RedirectStandardError = true };
    start.ArgumentList.Add("api");
    start.ArgumentList.Add(path);
    using var gh = Process.Start(start)!;
    var stdout = gh.StandardOutput.ReadToEndAsync();
    var stderr = gh.StandardError.ReadToEndAsync();
    await gh.WaitForExitAsync();
    if (gh.ExitCode == 0) return JsonDocument.Parse(await stdout).RootElement;
    var error = await stderr;
    return error.Contains("HTTP 404") ? null : throw new InvalidOperationException($"{path}: {error}");
}

record Result(string Name, string? Url, string Version, DateTimeOffset? Changed, string? Problem);
