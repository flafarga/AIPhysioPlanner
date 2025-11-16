# Configuration Guide

This guide will help you configure the AI Physio Planner application to work with Azure services.

## Prerequisites

1. .NET 8.0 SDK or later
2. Azure subscription
3. Azure OpenAI Service resource
4. Azure Storage Account
5. (Optional) Azure Key Vault for secrets management

## Step 1: Azure OpenAI Setup

1. Create an Azure OpenAI resource in the Azure Portal
2. Deploy a GPT-4 or GPT-3.5-turbo model
3. Note down:
   - Endpoint URL (e.g., `https://your-resource.openai.azure.com/`)
   - API Key
   - Deployment name (e.g., `gpt-4`)

## Step 2: Azure Blob Storage Setup

1. Create a Storage Account in the Azure Portal
2. Note down the connection string from "Access keys" section
3. The application will automatically create the container `physio-plans` on first use

## Step 3: Configure Backend

Edit `src/AIPhysioPlanner.Backend/appsettings.Development.json`:

```json
{
  "AzureOpenAI": {
    "Endpoint": "https://YOUR-RESOURCE-NAME.openai.azure.com/",
    "DeploymentName": "gpt-4",
    "ApiKey": "YOUR-API-KEY-HERE"
  },
  "AzureBlobStorage": {
    "ConnectionString": "YOUR-CONNECTION-STRING-HERE",
    "ContainerName": "physio-plans"
  }
}
```

**Important:** Never commit `appsettings.Development.json` to source control as it contains secrets.

## Step 4: Configure Frontend

The frontend is already configured to point to `https://localhost:7100` for the backend API.

If you need to change this, edit `src/AIPhysioPlanner.Frontend/wwwroot/appsettings.json`:

```json
{
  "ApiBaseUrl": "https://localhost:7100"
}
```

## Step 5: Running Locally

### Using Visual Studio

1. Set multiple startup projects:
   - Right-click solution → "Set Startup Projects"
   - Select "Multiple startup projects"
   - Set both projects to "Start"
2. Press F5 to run

### Using Command Line

**Terminal 1 (Backend):**
```bash
cd src/AIPhysioPlanner.Backend
dotnet run
```

**Terminal 2 (Frontend):**
```bash
cd src/AIPhysioPlanner.Frontend
dotnet run
```

The backend will run on `https://localhost:7100` and the frontend on `https://localhost:7001`.

## Step 6: Testing the Application

1. Navigate to `https://localhost:7001`
2. Click "Generate Plan"
3. Fill out the form with test data:
   - Pathology: "mild low-back pain"
   - Pain Level: "mild"
   - Mobility Level: "good"
   - Equipment: "yoga mat"
4. Click "Generate Plan"
5. Wait 10-20 seconds for the AI to generate your plan
6. View and download the PDF

## Using Azure Key Vault (Production)

For production, it's recommended to use Azure Key Vault to store secrets:

1. Create an Azure Key Vault
2. Add secrets:
   - `AzureOpenAI--ApiKey`
   - `AzureBlobStorage--ConnectionString`
3. Update `appsettings.json`:

```json
{
  "AzureKeyVault": {
    "VaultUri": "https://your-keyvault.vault.azure.net/"
  }
}
```

4. Add Key Vault configuration to `Program.cs`:

```csharp
if (!builder.Environment.IsDevelopment())
{
    var keyVaultUri = builder.Configuration["AzureKeyVault:VaultUri"];
    if (!string.IsNullOrEmpty(keyVaultUri))
    {
        builder.Configuration.AddAzureKeyVault(
            new Uri(keyVaultUri),
            new DefaultAzureCredential());
    }
}
```

## Common Issues

### CORS Errors

If you see CORS errors in the browser console:
- Check that the backend is running on the expected port (7100)
- Verify the frontend is configured to use the correct API URL
- Check that CORS is properly configured in `Program.cs`

### "Cannot generate SAS URI" Error

If you see this error when trying to download PDFs:
- You're using the emulator connection string in production
- Update to use a real Azure Storage connection string
- The connection string should start with `DefaultEndpointsProtocol=https`

### Azure OpenAI Rate Limits

If requests are failing due to rate limits:
- Check your Azure OpenAI quota in the Azure Portal
- Consider upgrading your tier
- Implement retry logic with exponential backoff

## Security Notes

1. Never commit secrets to source control
2. Use Azure Key Vault in production
3. Enable Azure AD authentication for production
4. Use Managed Identities when deploying to Azure
5. Keep the `.gitignore` file updated to exclude sensitive files

## Next Steps

- Set up CI/CD pipeline
- Configure Application Insights for monitoring
- Add authentication and user accounts
- Implement database storage for plans
- Add automated tests
