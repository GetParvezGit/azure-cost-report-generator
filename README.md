# azure-cost-report-generator

## Overview
This solution aims to provide an azure based cost reporting capability that collects Resource Group consumption data using Azure Cost Management APIs, applies custom naming and normalization logic, archives generated reports in Azure Blob Storage, then automatically delivers them to stakeholders through SMTP email notifications.

## Key Features

- Generate daily/periodic Azure cost reports as Excel files.
- Uses Azure Cost Management APIs
- Upload reports to Azure Blob Storage.
- Send reports via email using SMTP.
- Configurable via `local.settings.json` or environment variables.

## Prerequisites

- Visual Studio 2022 (with .NET 8 workload) or the .NET 8 SDK installed.
- Azure Functions Core Tools (for local function execution).
- An Azure Storage account if using blob storage.
- SMTP server credentials if using email delivery.

## Configuration

Configuration is read from `local.settings.json` (for local development) or environment variables in production. Important keys found in the repository's `local.settings.json` include:

- `AzureWebJobsStorage` - Storage connection string used by Functions host and blob uploads.
- `FUNCTIONS_WORKER_RUNTIME` - Runtime, set to `dotnet-isolated`.
- `TestSubscriptionId` - (Optional) subscription ID used when querying Azure consumption/costs.
- `NonprodTenantId` - Tenant ID used for authentication.
- `ClientId` / `ClientSecret` - Service principal credentials for Azure API access.
- `StorageConnectionString` - Connection string for the storage account used to upload reports.
- `ContainerName` - Blob container name where reports are stored.
- `Directory` - Optional virtual directory/path inside the container.
- `FileName` - File name template (supports date tokens, e.g. `{yyyyMMdd}`).
- `IsBlobRequired` / `IsEmailRequired` - Feature toggles for blob upload and email delivery.
- `FromEmail`, `ToEmails`, `CcEmails` - SMTP envelope and recipients.
- `SmtpHost`, `SmtpPort`, `SmtpUsername`, `SmtpPassword`, `EnableSsl` - SMTP delivery settings.
- `ScheduleTimer` - CRON expression for the timer-trigger schedule.

Sample `local.settings.json` file:
```
{
  "IsEncrypted": false,
  "Values": {
    "AzureWebJobsStorage": "<storage-connection-string>",
    "FUNCTIONS_WORKER_RUNTIME": "dotnet-isolated",

    "TestSubscriptionId": "<subscription-id>",
    "NonprodTenantId": "<tenant-id>",

    "ClientId": "<client-id>",
    "ClientSecret": "<client-secret>",

    "StorageConnectionString": "<storage-connection-string>",
    "ContainerName": "<container-name>",
    "Directory": "<directory-name>",
    "FileName": "AzureCostReport_{yyyyMMdd}.xlsx",

    "IsBlobRequired": true,
    "IsEmailRequired": true,

    "FromEmail": "<from-email-address>",
    "ToEmails": "<recipient-email-addresses>",
    "CcEmails": "<cc-email-addresses>",

    "SmtpHost": "<smtp-host>",
    "SmtpPort": 587,
    "SmtpUsername": "<smtp-username>",
    "SmtpPassword": "<smtp-password>",
    "EnableSsl": true,

    "ScheduleTimer": "<cron-expression>"
  }
}
```

**Notes:**
- Treat secrets (ClientSecret, SmtpPassword, connection strings) as sensitive. Do not commit production secrets to source control. Use Azure Key Vault or environment variables for production.

## Running Locally

1. Open the solution in Visual Studio 2022.
2. Ensure `local.settings.json` contains the required configuration for local testing.
3. Start the Functions project (F5) or run via the `func` CLI:

   - `func start --build` (requires Azure Functions Core Tools and .NET 8 SDK)

4. The Timer trigger will execute according to `ScheduleTimer`. For immediate testing, consider invoking the function manually or adjusting the schedule.

## Building and Testing

- Build with Visual Studio or `dotnet build` targeting .NET 8.
- Add unit/integration tests as needed. The repository currently focuses on the function implementation; add test projects following existing conventions.

## Deployment

- Deploy as an Azure Function App (Linux or Windows) targeting .NET 8 (isolated worker).
- Configure application settings in the Function App configuration (replace secrets with Key Vault references or secure app settings).
- Ensure the Function App has access to Azure resources (Storage, Cost Management APIs) using a managed identity or service principal.

## Security and Secrets

- Do not store production secrets in source control.
- Use Azure Key Vault, managed identities, or secure app settings for production credentials.

## Contributing

Follow contribution guidelines. In brief:

- Fork the repo and create feature branches
- Ensure builds and tests pass locally
- Open pull requests with clear descriptions and linked issues

## License

This project is provided under the MIT License. See LICENSE file for details. 

## Contact

For questions about the project or configuration, refer to repository maintainers or the person responsible for the Azure resources and SMTP settings.


This version maintains the original structure while ensuring clarity and coherence throughout the document. Each section is clearly defined, and the notes and guidelines are emphasized for better readability.
