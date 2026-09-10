# Azure Table Record Function

Inserts a named record in the configured Azure Storage table.

## Implemented behavior

GET `/api/StoreData?partitionKey=demo&rowKey=1&name=example&description=example` creates the table if absent and inserts a record. All four query fields are required.

## Technology and structure

C# / .NET 8; Azure Functions v4. Build system: .NET SDK / MSBuild.

Entry points: `TableStorage/Function1.cs`.

Project: `TableStorage/TableStorage.csproj`.

`host.json` configures the Functions host. The function source declares triggers and storage operations. `local.settings.example.json` is located beside the project; the real local settings file is ignored.

Declared packages:

- `Azure.Data.Tables` 12.9.0

- `Microsoft.NET.Sdk.Functions` 4.5.0

## Prerequisites

Install the .NET 8 SDK and restore the declared packages. For Functions, install Azure Functions Core Tools v4 compatible with .NET 8. Supply your own Azure Storage account and resource names. A general-purpose account supporting the required services is suitable; the connection string must permit resource creation and the documented data operations. No original account, subscription, endpoint or key is supplied.

## Configure your own storage

Run commands from the repository root. Copy the example, then edit only the ignored local file:

```powershell

Copy-Item "TableStorage/local.settings.example.json" "TableStorage/local.settings.json"

```

The example deliberately leaves account-specific values empty:

```json

{
  "IsEncrypted": false,
  "Values": {
    "AzureWebJobsStorage": "",
    "FUNCTIONS_WORKER_RUNTIME": "dotnet",
    "TableName": "",
    "FUNCTIONS_INPROC_NET8_ENABLED": "1"
  }
}

```

Set `Values.AzureWebJobsStorage` to your own connection string. Keep the supplied runtime settings. Set each resource-name field to a name you control.

Required settings:

- `AzureWebJobsStorage`

- `FUNCTIONS_WORKER_RUNTIME`

- `TableName`

- `FUNCTIONS_INPROC_NET8_ENABLED`

In Azure, configure these values as Function App application settings rather than deploying `local.settings.json`. Set `FUNCTIONS_EXTENSION_VERSION` to `~4` and select the .NET 8 stack. HTTP triggers require your own function key when hosted; send it in the `x-functions-key` header, not in source control. Local Core Tools normally disables key enforcement. Missing storage configuration prevents successful execution.

These functions retain the in-process model. The .NET 8 runtime flag is included in the local example. Microsoft ends in-process model support on November 10, 2026; a future isolated-worker migration is required for continued support ([Microsoft runtime guidance](https://learn.microsoft.com/en-us/azure/azure-functions/functions-dotnet-class-library)).

Resource names must satisfy the relevant Azure service rules. Choose lowercase container/share/queue names; table names use letters and numbers and start with a letter. Use a private blob container. No SQL database, migrations or external dataset is needed. The records or text described above are supplied through the forms or query parameters.

For local Blob/Queue/Table or Durable storage, Azurite can be used with `UseDevelopmentStorage=true` while its required endpoints are running. This is a local emulator setting, not a cloud credential.

## Install and build

```powershell

dotnet restore "TableStorage/TableStorage.csproj"

dotnet build "TableStorage/TableStorage.csproj"

```

## Test and run

No automated test project is included, so there is no repository test-suite command. Compilation is checked with the build command above. For a manual functional check, start the app, submit synthetic data using the documented route, and inspect your own storage resource. Never test using credentials copied from someone else.

```powershell

Set-Location "TableStorage"

func start

```

## Verification and current limitations

Verified on 2026-09-10: the .NET 8 build passed. The actual handler was invoked directly with a local test configuration. This does not verify the Functions host or a deployed endpoint.

Across the Azure projects, 22 local storage/configuration checks and 16 HTTP checks passed. Blob, Queue and Table operations used Azurite with a newly generated temporary test key; Files operations used a local protocol stub that checked the payload and signed test-account requests. No real Azure account or former third-party API was contacted. Live cloud permissions, deployment and Azure Files service behavior remain unverified.

Inserts only; an existing partition/row key pair can fail. No update, delete, list or conflict-recovery workflow is implemented.

## Security and excluded configuration

Original third-party credentials, account identifiers and deployment-specific configuration are not supplied. Each user must configure resources they own. Local settings, publishing profiles, private certificates, build output and machine-specific files are ignored. Do not commit real connection strings or keys. Published commit history was scanned as well as staged files.

This is a learning application. Web forms have no complete authentication/authorization workflow and some lack antiforgery enforcement; restrict access before exposing a deployment. Function demos accept data in query strings, which can be recorded in HTTP logs; use synthetic, non-sensitive test data. No production-hardening claim is made.
