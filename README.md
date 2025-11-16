# AI Physio Planner

AI-powered physiotherapy exercise plan generator built with .NET and Azure.

## 🚀 Quick Start

- **Local Development**: See [CONFIGURATION.md](CONFIGURATION.md)
- **Azure Deployment**: See [QUICK_START.md](QUICK_START.md) (15 minutes)
- **Complete Guide**: See [DEPLOY_AZURE.md](DEPLOY_AZURE.md)

## Overview

AI Physio Planner is a .NET web application that turns a patient's stated pathology into a safe, personalized mobility/stretching routine. The backend uses Azure OpenAI to generate structured exercise plans and the frontend displays them in a clean, accessible UI.

## Architecture

- **Frontend**: Blazor WebAssembly
- **Backend**: ASP.NET Core Minimal API
- **AI**: Azure OpenAI Service
- **Storage**: Azure Blob Storage
- **Secrets**: Azure Key Vault

## Features

- Generate personalized 4-6 exercise routines
- Evidence-based mobility and stretching exercises
- Clear dosage, progression, and safety notes
- Professional PDF export
- Secure cloud storage with shareable links
- Medical disclaimer on all outputs

## Prerequisites

- .NET 8.0 SDK or later
- Azure subscription with:
  - Azure OpenAI Service
  - Azure Blob Storage
  - Azure Key Vault (optional for production)

## Configuration

Update `appsettings.json` in the Backend project with your Azure credentials:

```json
{
  "AzureOpenAI": {
    "Endpoint": "your-endpoint",
    "DeploymentName": "your-deployment",
    "ApiKey": "your-key-or-use-keyvault"
  },
  "AzureBlobStorage": {
    "ConnectionString": "your-connection-string",
    "ContainerName": "physio-plans"
  }
}
```

## Running Locally

1. Start the backend API:
   ```bash
   cd src/AIPhysioPlanner.Backend
   dotnet run
   ```

2. Start the Blazor frontend:
   ```bash
   cd src/AIPhysioPlanner.Frontend
   dotnet run
   ```

3. Navigate to `https://localhost:7001` (frontend) or `https://localhost:7100` (backend API)

**See detailed configuration in [CONFIGURATION.md](CONFIGURATION.md)**

## Deploying to Azure

### Option 1: Automated Script (Recommended)

```powershell
# 1. Login to Azure
az login

# 2. Run deployment script
.\deploy-to-azure.ps1 `
  -ResourceGroup "rg-physio-planner" `
  -Location "eastus" `
  -OpenAIEndpoint "https://your-openai.openai.azure.com/" `
  -OpenAIKey "your-api-key" `
  -OpenAIDeploymentName "gpt-4"
```

### Option 2: Manual Deployment

See complete step-by-step guide in [DEPLOY_AZURE.md](DEPLOY_AZURE.md)

### Option 3: Quick Start Guide (15 min)

See [QUICK_START.md](QUICK_START.md) for rapid deployment with simplified steps.

### Option 4: Simple Deployment (No Key Vault)

See [DEPLOY_SIMPLE.md](DEPLOY_SIMPLE.md) for the simplest deployment using only App Settings.

## Project Structure

```
AIPhysioPlanner/
├── src/
│   ├── AIPhysioPlanner.Backend/     # ASP.NET Core API
│   │   ├── Models/                   # Data models and DTOs
│   │   ├── Services/                 # Business logic services
│   │   └── Program.cs                # API endpoints
│   └── AIPhysioPlanner.Frontend/    # Blazor WebAssembly
│       ├── Pages/                    # Blazor pages
│       ├── Components/               # Reusable components
│       └── Services/                 # HTTP client services
└── AIPhysioPlanner.sln
```

## 📚 Documentation

- **[CONFIGURATION.md](CONFIGURATION.md)** - Local development configuration
- **[QUICK_START.md](QUICK_START.md)** - Quick Azure deployment guide (15 min)
- **[DEPLOY_SIMPLE.md](DEPLOY_SIMPLE.md)** - Simplified deployment without Key Vault
- **[DEPLOY_AZURE.md](DEPLOY_AZURE.md)** - Complete Azure deployment guide
- **[KEY_VAULT_QUICK_GUIDE.md](KEY_VAULT_QUICK_GUIDE.md)** - Azure Key Vault setup (5 min)
- **[AZURE_KEY_VAULT_SETUP.md](AZURE_KEY_VAULT_SETUP.md)** - Complete Key Vault guide
- **[deploy-to-azure.ps1](deploy-to-azure.ps1)** - Automated deployment script
- **[setup-keyvault.ps1](setup-keyvault.ps1)** - Automated Key Vault configuration
- **[configure-azure-simple.ps1](configure-azure-simple.ps1)** - Simple configuration script

## 💰 Estimated Azure Costs

- Azure OpenAI: ~$0.03-0.12 per generated plan
- App Service (B1): ~$13/month
- Storage Account: ~$0.02/GB/month
- Static Web App: Free (Standard tier)

**Total estimate: $15-20/month** (varies by usage)

## 🛠️ Technology Stack

- **.NET 8.0** - Core framework
- **Blazor WebAssembly** - Interactive frontend
- **ASP.NET Core Minimal API** - RESTful backend
- **Azure OpenAI** - AI-powered plan generation
- **QuestPDF** - Professional PDF generation
- **Azure Blob Storage** - File storage
- **Azure Key Vault** - Secure secrets management
- **Azure Static Web Apps** - Frontend hosting
- **Azure App Service** - Backend hosting

## 🔐 Secrets Management

### Local Development
Use `appsettings.Development.json` (excluded from Git):
```json
{
  "AzureOpenAI": {
    "Endpoint": "https://...",
    "ApiKey": "your-key"
  }
}
```

### Production (Azure)

#### Option 1: Azure Key Vault (Recommended)
Use **Azure Key Vault** with environment variable `AZURE_KEY_VAULT_URI`:
- Secrets are automatically loaded from Key Vault
- Uses Managed Identity (no credentials in code)
- See: [KEY_VAULT_QUICK_GUIDE.md](KEY_VAULT_QUICK_GUIDE.md)

#### Option 2: App Settings (Simpler)
Configure secrets directly in Azure App Service settings:
- Faster to set up
- Good for development/testing
- See: [DEPLOY_SIMPLE.md](DEPLOY_SIMPLE.md)

## API Endpoints

- `GET /api/health` - Health check
- `POST /api/plans/generate` - Generate new exercise plan
- `GET /api/plans/{id}` - Get specific plan
- `GET /api/plans` - Get all plans
- `GET /api/plans/{id}/pdf` - Get PDF URL
- `DELETE /api/plans/{id}` - Delete plan

## Development

### Backend
```bash
cd src/AIPhysioPlanner.Backend
dotnet watch run
```

### Frontend
```bash
cd src/AIPhysioPlanner.Frontend
dotnet watch run
```

### Build
```bash
dotnet build
```

### Publish
```bash
dotnet publish -c Release
```

## Security Notes

- Never commit secrets to Git
- Use Azure Key Vault for production
- Use `appsettings.Development.json` for local development (excluded from Git)
- Enable HTTPS redirect in production
- Configure CORS appropriately for your frontend URL

## Troubleshooting

### Backend returns 500 error
- Check Azure OpenAI endpoint and API key
- Verify Blob Storage connection string
- Check logs: `az webapp log tail --name your-app --resource-group your-rg`

### Frontend doesn't load
- Verify `appsettings.json` has correct backend URL
- Check `web.config` is deployed
- Verify CORS is configured in backend

### CORS errors
- Ensure frontend URL is in backend CORS policy (Program.cs line 40-43)
- Restart backend after changing CORS settings

## Contributing

This is a demonstration project. Feel free to fork and modify for your needs.

## Disclaimer

This application is for demonstration purposes. Always consult with qualified healthcare professionals for actual patient care. Generated exercise plans are AI-generated and should be reviewed by licensed physiotherapists before use.

## License

Copyright (c) 2025. All rights reserved.
