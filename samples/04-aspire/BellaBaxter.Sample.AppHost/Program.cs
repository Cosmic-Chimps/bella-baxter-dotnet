using Aspire.Hosting;
// AddBaxter()/WithReference() live in the Aspire.Hosting namespace, not in one named after
// the package — the `using BellaBaxter.Aspire.Configuration;` that used to be here names a
// namespace the package does not declare.

var builder = DistributedApplication.CreateBuilder(args);

// ── Declare the Baxter connection ──────────────────────────────────────────
// AddBaxter() creates a named resource that holds the Baxter URL.
// The API key is read from an Aspire secret parameter
// (store via: dotnet user-secrets set "Parameters:bella-api-key" "bax-...")
//
// The API key already encodes which project+environment it targets —
// no separate environmentSlug is needed.
//
// WithReference(baxter) injects two env vars into the target project:
//   BellaBaxter__BaxterUrl  → https://baxter.example.com
//   BellaBaxter__ApiKey     → bax-...   (from secret parameter, masked in dashboard)
//
// The Api project calls builder.Configuration.AddBellaSecrets() at startup —
// IConfiguration picks up the injected env vars automatically.
var baxter = builder.AddBaxter(name: "baxter", baxterUrl: "https://baxter.example.com");

// ──────────────────────────────────────────────────────────────────────────

var api = builder
    .AddDotnetProject("api", "../BellaBaxter.Sample.Api/BellaBaxter.Sample.Api.csproj")
    .WithReference(baxter)
    .WaitFor(baxter);

builder.Build().Run();
