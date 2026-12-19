# AGENTS.md

## Project

Signal.Bot -- typed C# NuGet client for the
[signal-cli REST API](https://github.com/bbernhard/signal-cli-rest-api).
Wraps every signal-cli endpoint as a strongly-typed request record, with R3
Observable streams for real-time message reception via WebSocket. AOT-compatible,
source-generated System.Text.Json serialization.

## Conventions reference

Anvil (https://anvil.st0o0.net) is binding for all C# in this repository. It is a requirement, not background reading.

- Index of pages: https://anvil.st0o0.net/llms.txt (full text: https://anvil.st0o0.net/llms-full.txt)
- Look conventions and library docs up with the `snotra` MCP tools (`search_docs`, `read_page`, `list_pages`) before fetching URLs; the sources are listed in `.snotra.json`.
- Read the matching Anvil page before writing or changing code in an area. If the `anvil` Claude Code plugin is installed it hands the page over on the first edit per topic; otherwise read it yourself.
- When delegating C# work to a subagent, state in the prompt that Anvil is binding.

Below are Signal.Bot-specific extensions and overrides. When a rule here conflicts with Anvil, this file wins.

## Hard rules

These rules are binding and repeat the most-violated parts of Anvil. They are not the whole of Anvil: read the matching page (snotra `read_page`) before working in an area.

### Always

- Every new enum starts with `Unknown = 0`; every member of a persistence enum has an explicit `int` value that is never changed, reused or reordered.
- Convert between enum types only with an exhaustive `switch` expression whose `_ => throw new ArgumentOutOfRangeException(...)` arm covers `Unknown`; never `(Target)(int)source`.
- Never use `string` for a value from a known finite set and never call `.ToString()` on an enum in a response.
- Never modify `.editorconfig` (no custom style or naming rules, no severity changes), add `<NoWarn>` or `#pragma warning disable`; fix the code. The build stays at 0 warnings; run `dotnet format` after editing `.cs` files.
- Add and remove packages only with `dotnet add package` / `dotnet remove package`, never by editing `.csproj` or `Directory.Packages.props` by hand.
- No `async void`, `.Result` or `.Wait()`; pass a `CancellationToken` through wherever the signature allows one; inject `TimeProvider`, never read `DateTime.Now` / `DateTime.UtcNow`.
- Tests assert the exact value (never only "not null" or "did not throw"), never use `Thread.Sleep` / `Task.Delay`, and pass `TestContext.Current.CancellationToken`.

Details: `/csharp/coding-standards/`, `/csharp/async-patterns/`, `/csharp/type-design/`, `/csharp/enum-conventions/`, `/testing/philosophy/`, `/testing/assertions/`, `/getting-started/project-scaffolding/`.

## Solution structure

```
src/
  Signal.slnx
  Signal.Bot/                    # Core library (NuGet package)
  Signal.Bot.UnitTests/          # Unit tests (NSubstitute)
  Signal.Bot.IntegrationTests/   # Integration tests (WireMock.Net)
  Signal.Bot.Example/            # ASP.NET Core example app (PublishAot)
  Signal.Bot.Example.Env/        # Aspire AppHost for example
docs/                            # VitePress documentation site
```

## Build & test

Build from the repo root, test from `src/` (`global.json` with the Microsoft.Testing.Platform runner lives there;
from the root `dotnet test --solution` fails with MSB1001):

```powershell
dotnet build src/Signal.slnx
cd src && dotnet test --solution Signal.slnx
```

Solution file: `src/Signal.slnx`. Base project structure rules (.slnx, CPM,
global.json): see Anvil project structure conventions.

## Architecture guardrails

- **AOT compatibility is non-negotiable.** `IsAotCompatible=true` and
  `EnableTrimAnalyzer=true` are set. Never use reflection-based serialization,
  `dynamic`, `Activator.CreateInstance`, or any type not registered in
  `JsonBotSerializerContext` (internal on purpose: the generated context must not
  be part of the public API; tests reach it via `InternalsVisibleTo`).
- **Public API is pinned by `Microsoft.CodeAnalysis.PublicApiAnalyzers`.** A new
  public member goes into `src/Signal.Bot/PublicAPI.Unshipped.txt` (IDE code fix or
  `dotnet format analyzers --diagnostics RS0016`). Removing or changing a shipped
  member is a breaking change: it needs a `*REMOVED*` entry and a `feat!`/`fix!`
  commit. At release the unshipped entries move to `PublicAPI.Shipped.txt`. A NEW
  overload with optional parameters next to an existing one triggers RS0026; do not
  suppress it, use distinct overloads without optional parameters instead.
- **Wire-format contracts.** Never remove or change `[JsonPropertyName]`
  attributes on existing properties. These are the API wire format.
- **Serializer context registration.** Every new serializable type (request or
  response) must be registered as `[JsonSerializable(typeof(T))]` in
  `JsonBotSerializerContext`. Collection types too (e.g. `List<T>`).
- **Dependency-light library.** Do not add NuGet packages without good reason.
  This is a library consumed by others.
- **No real API calls in tests.** Unit tests mock HttpClient via NSubstitute.
  Integration tests use WireMock.Net. Never call the real Signal API.

## Area guides

Area-specific rules live in `.claude/rules/`. Claude Code loads a file automatically when it reads or
edits a matching path; every other agent reads the matching file before working in that area.

| Working on | Read |
|------------|------|
| Request records, response types, serializer context, endpoint extension methods | `requests.md` (request/response pattern, request pipeline, adding an endpoint) |
| Unit or integration tests | `testing.md` |

## Namespaces

- `Signal.Bot` -- core interfaces, client, options, extension methods
- `Signal.Bot.Args` -- event arguments
- `Signal.Bot.Exceptions` -- custom exceptions
- `Signal.Bot.Internal` -- internal helpers (InternalsVisibleTo test projects)
- `Signal.Bot.Polling` -- WebSocket receiver, polling
- `Signal.Bot.Requests` -- API request records
- `Signal.Bot.Serialization` -- JSON converters, serializer context
- `Signal.Bot.Types` -- API response/DTO types

## C# conventions

Base rules: see Anvil C# Conventions. Additional Signal.Bot rules:

- `record` for all DTOs (requests and types) with `{ get; set; }` properties.
- XML doc comments on all public APIs (`GenerateDocumentationFile=true`).
- `[JsonPropertyName("snake_case")]` on all serialized properties.
- `ConfigureAwait(false)` on all async calls in the library.

## Commits & CI

- Conventional commits enforced by commitlint: `feat:`, `fix:`, `chore:`,
  `refactor:`, `ci:`, `docs:`.
- CI runs on PRs through `ci.yml`, which calls the shared `dotnet-ci.yml` (build + test) and `commitlint.yml` workflows from `st0o0/github-workflows`.
- Releases via release-please -> NuGet publish.
- Security: Trivy FS scan on dependency changes + weekly schedule.

## Tech stack

- .NET 10 (`net10.0`), C# latest
- Central Package Management (`Directory.Packages.props`)
- R3 (reactive streams), WebSocket.Rx (WebSocket client)
- xunit v3 (`xunit.v3.mtp-v2`), NSubstitute, WireMock.Net
- Source-generated System.Text.Json (`JsonBotSerializerContext`)
- SourceLink, embedded debug symbols

## References

- signal-cli REST API: https://github.com/bbernhard/signal-cli-rest-api
- signal-cli REST API swagger: https://bbernhard.github.io/signal-cli-rest-api/
