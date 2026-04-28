# C# Worker Service

This repository now includes a .NET 8 worker service scaffold that can host recurring background jobs.

## What is included

- `Program.cs` to configure and run the host.
- `Worker.cs` implementing `BackgroundService`.
- `WorkerOptions.cs` for strongly typed configuration.
- `appsettings.json` and `appsettings.Development.json` with sample values.

## Run locally

```bash
dotnet restore
dotnet run
```

## Configure

Edit the `Worker` section in appsettings:

- `JobName`: Friendly name shown in logs.
- `IntervalSeconds`: Delay between each job iteration.

## Next step

Replace the `TODO` section inside `Worker.ExecuteAsync` with your requirement-specific business logic.
