#:sdk Aspire.AppHost.Sdk@13.6.5
#:package Aspire.Hosting.PostgreSQL@13.6.5

// dockerlab AppHost: models the services under ../services so they can be run,
// health-checked and inspected from the Aspire dashboard (`aspire run` from the repo root).
//
// Pick stacks with DOCKERLAB_STACKS (comma separated, default "r"):
//   DOCKERLAB_STACKS=r,llm,bi,orchestration aspire run     (or "all")
// R images extend local bases: run `scripts/build.sh bases` once before starting the r stack.

var builder = DistributedApplication.CreateBuilder(args);

var stacks = (Environment.GetEnvironmentVariable("DOCKERLAB_STACKS") ?? "r")
    .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
bool On(string stack) => stacks.Contains("all") || stacks.Contains(stack);

// ---- r: legacy R 3.6.3 images -------------------------------------------------
if (On("r"))
{
    builder.AddDockerfile("radiant", "../apps/radiant")
        .WithHttpEndpoint(targetPort: 8080)
        .WithHttpHealthCheck("/");

    builder.AddDockerfile("resquisse", "../apps/resquisse")
        .WithHttpEndpoint(targetPort: 8000)
        .WithHttpHealthCheck("/");

    builder.AddDockerfile("rplumber", "../services/rplumber")
        .WithHttpEndpoint(targetPort: 8000)
        .WithHttpHealthCheck("/health");

    // Rserve speaks its own protocol, not HTTP: no HTTP health check. Aspire's proxy
    // listens on localhost only, which is what Rserve needs (it has no authentication).
    builder.AddDockerfile("rserve", "../services/rserve")
        .WithEndpoint(targetPort: 6311, name: "rserve", scheme: "tcp");
}

// ---- llm: LiteLLM proxy + Postgres --------------------------------------------
if (On("llm"))
{
    var pg = builder.AddPostgres("llm-pg").WithDataVolume();
    var db = pg.AddDatabase("litellm");

    // dev-only default; override with user-secrets: Parameters:litellm-master-key
    var masterKey = builder.AddParameter("litellm-master-key", () => "sk-dockerlab-dev", secret: true);
    // no default: Aspire asks for it in the dashboard (or Parameters:anthropic-api-key)
    var anthropicKey = builder.AddParameter("anthropic-api-key", secret: true);

    builder.AddDockerfile("litellm", "../services/litellm")
        .WithHttpEndpoint(targetPort: 4000)
        .WithHttpHealthCheck("/health/liveliness")
        .WithEnvironment("LITELLM_MASTER_KEY", masterKey)
        .WithEnvironment("ANTHROPIC_API_KEY", anthropicKey)
        .WithEnvironment("DATABASE_URL",
            ReferenceExpression.Create($"postgresql://postgres:{pg.Resource.PasswordParameter}@llm-pg:5432/litellm"))
        .WaitFor(db);
}

// ---- bi: Apache Superset + Postgres ---------------------------------------------
if (On("bi"))
{
    var pg = builder.AddPostgres("bi-pg").WithDataVolume();
    var db = pg.AddDatabase("superset");
    var secretKey = builder.AddParameter("superset-secret-key",
        () => "dockerlab-dev-only-secret-key-change-me", secret: true);

    builder.AddDockerfile("superset", "../apps/superset")
        .WithHttpEndpoint(targetPort: 8088)
        .WithHttpHealthCheck("/health")
        .WithEnvironment("SUPERSET_SECRET_KEY", secretKey)
        .WithEnvironment("DATABASE_URL",
            ReferenceExpression.Create($"postgresql+psycopg2://postgres:{pg.Resource.PasswordParameter}@bi-pg:5432/superset"))
        .WaitFor(db);
}

// ---- orchestration: Apache Airflow + Postgres -----------------------------------
if (On("orchestration"))
{
    var pg = builder.AddPostgres("airflow-pg").WithDataVolume();
    var db = pg.AddDatabase("airflow");

    builder.AddDockerfile("airflow", "../apps/airflow")
        .WithHttpEndpoint(targetPort: 8080)
        .WithHttpHealthCheck("/health")
        .WithEnvironment("AIRFLOW__DATABASE__SQL_ALCHEMY_CONN",
            ReferenceExpression.Create($"postgresql+psycopg2://postgres:{pg.Resource.PasswordParameter}@airflow-pg:5432/airflow"))
        .WaitFor(db);
}

builder.Build().Run();
