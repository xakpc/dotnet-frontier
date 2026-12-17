# Contributing to .NET Frontier

There are two ways to add a project:

- **Open an issue.** [Fill in the form](https://github.com/xakpc/dotnet-frontier/issues/new?template=01_suggest_project.yml) and the curator will add the project if it fits.
- **Submit a pull request.** Add the entry to `README.md` yourself, using the format below.

## What fits

We generally want projects before version 1.0, including ones with no release yet.

It should also do at least one of these:

- Push .NET into new or unconventional domains.
- Explore an interesting technical approach.
- Challenge assumptions about what C# and .NET can do.
- Advance the ecosystem beyond established solutions.

Prototypes, experiments, and early-stage research are welcome. Stars and production readiness don't matter.

Self-promotion is welcome if the project fits. Please say that it's yours.

A good project may still be declined if it solves a familiar problem in a familiar way.

## Entry format

Add one row to the end of the table in the matching section:

```markdown
| [Project](https://github.com/owner/repo) | What it is, in one sentence. | ![Version](https://img.shields.io/github/v/release/owner/repo?include_prereleases&label=) | ![Last activity](https://img.shields.io/github/last-commit/owner/repo?label=) |
```

- Link to the source repository, or to the project's site if there is no public repository.
- Write one factual sentence that ends with a period.
- Say what the project does and what is unusual about it. Skip words like "best", "blazing fast", and "modern".
- Replace `owner/repo` in both badges too. They show the latest version and the last change, and update by themselves.
- If the project publishes only to NuGet, use `https://img.shields.io/nuget/vpre/PACKAGE?label=` for the version. If it has no release, write "No release".
- If there is no public repository, write "Not public yet" for the last activity.
- List a project once, in the section that fits it best.

The README only shows sections that have projects. If yours is missing, add it just before Graduated, and to the contents list:

```markdown
## Section name

| Project | Description | Version | Last activity |
|---|---|---|---|
| [Project](https://github.com/owner/repo) | What it is, in one sentence. | ![Version](https://img.shields.io/github/v/release/owner/repo?include_prereleases&label=) | ![Last activity](https://img.shields.io/github/last-commit/owner/repo?label=) |
```

The [suggestion form](https://github.com/xakpc/dotnet-frontier/issues/new?template=01_suggest_project.yml) lists the planned sections. If none fits, suggest a new one.

## Staying on the list

A weekly check reads each project's latest release and last commit. It reports the following, and the curator decides what to do:

- **Reached 1.0:** the project usually moves to Graduated.
- **No commits for 180 days, archived, or gone:** the project may be removed.

To run the check yourself, install the .NET 10 SDK and the [GitHub CLI](https://cli.github.com), then run:

```sh
dotnet run scripts/check-projects.cs
```

## Pull requests

- Submit one project per pull request.
- Check the README and the [existing issues and pull requests](https://github.com/xakpc/dotnet-frontier/issues?q=) for duplicates first.
- Explain in the description what makes the project interesting.

## Corrections

Found a dead link, an outdated description, or a project in the wrong section? [Report it](https://github.com/xakpc/dotnet-frontier/issues/new?template=02_fix_entry.yml) or send a pull request.

## License

By contributing, you agree to release your contribution under [CC0 1.0](LICENSE).
