# Azure Key Vault Configuration Guide

Esta guía explica cómo configurar Azure Key Vault para almacenar de forma segura los secretos de la aplicación en producción.

## 🔑 ¿Qué es Azure Key Vault?

Azure Key Vault es un servicio de Azure que almacena secretos, claves y certificados de forma segura. En lugar de tener las API keys y connection strings en tu código o configuración, se almacenan en Key Vault.

## 🏗️ Arquitectura

```
Desarrollo Local:
  appsettings.Development.json → Aplicación

Producción:
  Azure Key Vault → Managed Identity → App Service → Aplicación
```

## 📋 Paso a Paso

### 1. Crear Azure Key Vault

#### Opción A: Portal de Azure

1. Ve a https://portal.azure.com
2. Buscar "Key Vault" → "Create"
3. Configuración:
   - **Subscription**: Tu suscripción
   - **Resource Group**: `rg-physio-planner`
   - **Key vault name**: `kv-physio-planner` (debe ser único globalmente)
   - **Region**: `East US` (misma región que tus otros recursos)
   - **Pricing tier**: `Standard`
4. Click "Review + Create" → "Create"

#### Opción B: Azure CLI

```bash
az keyvault create \
  --name kv-physio-planner \
  --resource-group rg-physio-planner \
  --location eastus
```

### 2. Agregar Secretos al Key Vault

Los secretos en Key Vault usan `--` (doble guión) en lugar de `:` (dos puntos).

#### Opción A: Portal de Azure

1. Ve a tu Key Vault → "Secrets" (en el menú izquierdo)
2. Click "+ Generate/Import"
3. Agregar cada secreto:

**Azure OpenAI Secrets:**
- **Name**: `AzureOpenAI--Endpoint`
  - **Value**: `https://your-openai.openai.azure.com/`

- **Name**: `AzureOpenAI--ApiKey`
  - **Value**: `tu-api-key-de-openai`

- **Name**: `AzureOpenAI--DeploymentName`
  - **Value**: `gpt-4`

**Azure Blob Storage Secrets:**
- **Name**: `AzureBlobStorage--ConnectionString`
  - **Value**: `DefaultEndpointsProtocol=https;AccountName=...`

- **Name**: `AzureBlobStorage--ContainerName`
  - **Value**: `physio-plans`

#### Opción B: Azure CLI

```bash
# Azure OpenAI
az keyvault secret set \
  --vault-name kv-physio-planner \
  --name "AzureOpenAI--Endpoint" \
  --value "https://your-openai.openai.azure.com/"

az keyvault secret set \
  --vault-name kv-physio-planner \
  --name "AzureOpenAI--ApiKey" \
  --value "tu-api-key-aqui"

az keyvault secret set \
  --vault-name kv-physio-planner \
  --name "AzureOpenAI--DeploymentName" \
  --value "gpt-4"

# Azure Blob Storage
az keyvault secret set \
  --vault-name kv-physio-planner \
  --name "AzureBlobStorage--ConnectionString" \
  --value "DefaultEndpointsProtocol=https;AccountName=..."

az keyvault secret set \
  --vault-name kv-physio-planner \
  --name "AzureBlobStorage--ContainerName" \
  --value "physio-plans"
```

### 3. Habilitar Managed Identity en el App Service

La Managed Identity permite que tu App Service acceda a Key Vault sin necesidad de credenciales.

#### Opción A: Portal de Azure

1. Ve a tu App Service (`app-physio-backend`)
2. En el menú izquierdo: "Identity"
3. Tab "System assigned"
4. Status: **On**
5. Click "Save"
6. Copiar el **Object (principal) ID** que aparece

#### Opción B: Azure CLI

```bash
az webapp identity assign \
  --name app-physio-backend \
  --resource-group rg-physio-planner
```

### 4. Dar Permisos al App Service para Acceder a Key Vault

#### Opción A: Portal de Azure

1. Ve a tu Key Vault (`kv-physio-planner`)
2. En el menú izquierdo: "Access policies"
3. Click "+ Create"
4. **Secret permissions**: Selecciona "Get" y "List"
5. Click "Next"
6. **Principal**: Busca el nombre de tu App Service (`app-physio-backend`)
7. Click "Next" → "Next" → "Create"

#### Opción B: Azure CLI

```bash
# Obtener el Object ID del App Service
APP_OBJECT_ID=$(az webapp identity show \
  --name app-physio-backend \
  --resource-group rg-physio-planner \
  --query principalId \
  --output tsv)

# Dar permisos
az keyvault set-policy \
  --name kv-physio-planner \
  --object-id $APP_OBJECT_ID \
  --secret-permissions get list
```

### 5. Configurar Variable de Entorno en App Service

Ahora configura la variable de entorno que apunta al Key Vault:

#### Opción A: Portal de Azure

1. Ve a tu App Service (`app-physio-backend`)
2. En el menú izquierdo: "Configuration"
3. Tab "Application settings"
4. Click "+ New application setting"
5. **Name**: `AZURE_KEY_VAULT_URI`
6. **Value**: `https://kv-physio-planner.vault.azure.net/`
7. Click "OK" → "Save"

#### Opción B: Azure CLI

```bash
az webapp config appsettings set \
  --name app-physio-backend \
  --resource-group rg-physio-planner \
  --settings AZURE_KEY_VAULT_URI="https://kv-physio-planner.vault.azure.net/"
```

### 6. Reiniciar App Service

```bash
az webapp restart \
  --name app-physio-backend \
  --resource-group rg-physio-planner
```

O en el Portal: App Service → Overview → Restart

## ✅ Verificación

### 1. Verificar que Managed Identity está habilitada:

```bash
az webapp identity show \
  --name app-physio-backend \
  --resource-group rg-physio-planner
```

Debe mostrar un `principalId`.

### 2. Verificar variable de entorno:

```bash
az webapp config appsettings list \
  --name app-physio-backend \
  --resource-group rg-physio-planner \
  | grep AZURE_KEY_VAULT_URI
```

### 3. Probar la aplicación:

1. Ve a tu aplicación frontend
2. Intenta generar un plan de ejercicios
3. Si funciona correctamente, Key Vault está configurado ✅

### 4. Ver logs para debug:

```bash
az webapp log tail \
  --name app-physio-backend \
  --resource-group rg-physio-planner
```

Busca errores relacionados con Key Vault o configuración.

## 🔧 Cómo Funciona

### Desarrollo Local (appsettings.Development.json)

```csharp
// Program.cs detecta que estás en Development
if (!builder.Environment.IsDevelopment())
{
    // Este código NO se ejecuta en desarrollo local
    // Usa appsettings.Development.json
}
```

Tu `appsettings.Development.json`:
```json
{
  "AzureOpenAI": {
    "Endpoint": "https://...",
    "ApiKey": "tu-key-local"
  }
}
```

### Producción (Azure Key Vault)

```csharp
if (!builder.Environment.IsDevelopment())
{
    // Lee la variable de entorno
    var keyVaultUri = Environment.GetEnvironmentVariable("AZURE_KEY_VAULT_URI");

    // Carga secretos de Key Vault
    builder.Configuration.AddAzureKeyVault(
        new Uri(keyVaultUri),
        new DefaultAzureCredential()); // Usa Managed Identity
}
```

El código lee:
- `builder.Configuration["AzureOpenAI:Endpoint"]`

Key Vault lo traduce de:
- Secret: `AzureOpenAI--Endpoint` → Config: `AzureOpenAI:Endpoint`

## 📝 Convención de Nombres

| Configuración en Código | Secret en Key Vault |
|-------------------------|---------------------|
| `AzureOpenAI:Endpoint` | `AzureOpenAI--Endpoint` |
| `AzureOpenAI:ApiKey` | `AzureOpenAI--ApiKey` |
| `AzureOpenAI:DeploymentName` | `AzureOpenAI--DeploymentName` |
| `AzureBlobStorage:ConnectionString` | `AzureBlobStorage--ConnectionString` |
| `AzureBlobStorage:ContainerName` | `AzureBlobStorage--ContainerName` |

**Nota**: Se usa `--` (doble guión) en vez de `:` porque Key Vault no permite dos puntos en los nombres.

## 🚨 Troubleshooting

### Error: "AZURE_KEY_VAULT_URI environment variable must be set"

**Causa**: La variable de entorno no está configurada en el App Service.

**Solución**:
```bash
az webapp config appsettings set \
  --name app-physio-backend \
  --resource-group rg-physio-planner \
  --settings AZURE_KEY_VAULT_URI="https://kv-physio-planner.vault.azure.net/"
```

### Error: "Access denied" o "Forbidden"

**Causa**: El App Service no tiene permisos para leer el Key Vault.

**Solución**:
1. Verificar que Managed Identity está habilitada
2. Verificar los permisos en Key Vault → Access policies

### Error: "Secret not found"

**Causa**: El nombre del secreto no coincide.

**Solución**:
- Verificar que usas `--` (doble guión) en Key Vault
- Ejemplo: `AzureOpenAI--ApiKey` (no `AzureOpenAI:ApiKey`)

### La aplicación funciona localmente pero no en Azure

**Causa**: Key Vault no está configurado correctamente.

**Pasos de debug**:
1. Ver logs: `az webapp log tail --name app-physio-backend --resource-group rg-physio-planner`
2. Verificar secretos en Key Vault
3. Verificar permisos de Managed Identity
4. Verificar variable de entorno `AZURE_KEY_VAULT_URI`

## 🔐 Mejores Prácticas de Seguridad

1. ✅ **Nunca** commitees secretos a Git
2. ✅ Usa Key Vault para **producción**
3. ✅ Usa `appsettings.Development.json` (excluido de Git) para **desarrollo local**
4. ✅ Usa Managed Identity (no guardes credenciales)
5. ✅ Rota los secretos periódicamente
6. ✅ Da solo los permisos mínimos necesarios (Get, List)
7. ✅ Habilita logging y auditoría en Key Vault

## 📚 Referencias

- [Azure Key Vault Documentation](https://docs.microsoft.com/en-us/azure/key-vault/)
- [Managed Identity Documentation](https://docs.microsoft.com/en-us/azure/active-directory/managed-identities-azure-resources/)
- [Configuration in ASP.NET Core](https://docs.microsoft.com/en-us/aspnet/core/fundamentals/configuration/)

## 💰 Costos

Azure Key Vault:
- **Operaciones**: $0.03 por 10,000 operaciones
- **Secretos**: Primeros 10,000 gratis

Para esta aplicación: **< $1/mes** (prácticamente gratis)
