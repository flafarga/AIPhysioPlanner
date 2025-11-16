using AIPhysioPlanner.Backend.Models;
using AIPhysioPlanner.Backend.Services;
using Azure.AI.OpenAI;
using Azure.Identity;
using Azure.Security.KeyVault.Secrets;
using Azure.Storage.Blobs;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

// Configure Azure Key Vault for production (optional - uses environment variable)
if (!builder.Environment.IsDevelopment())
{
    var keyVaultUri = Environment.GetEnvironmentVariable("AZURE_KEY_VAULT_URI");

    if (!string.IsNullOrEmpty(keyVaultUri))
    {
        // Use Managed Identity in production (no credentials needed when running in Azure)
        var secretClient = new SecretClient(new Uri(keyVaultUri), new DefaultAzureCredential());
        builder.Configuration.AddAzureKeyVault(secretClient, new Azure.Extensions.AspNetCore.Configuration.Secrets.KeyVaultSecretManager());

        Console.WriteLine($"✓ Azure Key Vault configured: {keyVaultUri}");
    }
    else
    {
        // Key Vault not configured - will use environment variables or appsettings
        Console.WriteLine("⚠ Azure Key Vault not configured. Using environment variables.");
    }
}

// Add services to the container
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configure CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowBlazorClient", policy =>
    {
        policy.WithOrigins(
                "https://localhost:5001",
                "https://localhost:7001",
                "http://localhost:5000",
                "https://aiphysioplannerfrontend-fqeedbg4hweaevcq.canadacentral-01.azurewebsites.net"
            )
            .AllowAnyMethod()
            .AllowAnyHeader();
    });
});

// Configure Azure OpenAI
var openAIEndpoint = builder.Configuration["AzureOpenAI:Endpoint"]
    ?? throw new InvalidOperationException("AzureOpenAI:Endpoint not configured");
var openAIKey = builder.Configuration["AzureOpenAI:ApiKey"];

OpenAIClient openAIClient;
if (!string.IsNullOrEmpty(openAIKey))
{
    // Use API Key authentication
    openAIClient = new OpenAIClient(new Uri(openAIEndpoint), new Azure.AzureKeyCredential(openAIKey));
}
else
{
    // Use Azure AD authentication (for production with Key Vault)
    openAIClient = new OpenAIClient(new Uri(openAIEndpoint), new DefaultAzureCredential());
}
builder.Services.AddSingleton(openAIClient);

// Configure Azure Blob Storage
var blobConnectionString = builder.Configuration["AzureBlobStorage:ConnectionString"]
    ?? throw new InvalidOperationException("AzureBlobStorage:ConnectionString not configured");
var blobServiceClient = new BlobServiceClient(blobConnectionString);
builder.Services.AddSingleton(blobServiceClient);

// Register application services
builder.Services.AddScoped<IAIExercisePlannerService, AIExercisePlannerService>();
builder.Services.AddScoped<IPdfGeneratorService, PdfGeneratorService>();
builder.Services.AddScoped<IBlobStorageService, BlobStorageService>();

// In-memory storage for plans (in production, use a database)
builder.Services.AddSingleton<Dictionary<string, ExercisePlan>>();

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("AllowBlazorClient");

// API Endpoints

// Health check endpoint
app.MapGet("/api/health", () => Results.Ok(new { status = "healthy", timestamp = DateTime.UtcNow }))
    .WithName("HealthCheck");

// Generate exercise plan endpoint
app.MapPost("/api/plans/generate", async (
    [FromBody] ExercisePlanRequest request,
    [FromServices] IAIExercisePlannerService aiService,
    [FromServices] IPdfGeneratorService pdfService,
    [FromServices] IBlobStorageService blobService,
    [FromServices] Dictionary<string, ExercisePlan> planStore,
    ILogger<Program> logger) =>
{
    try
    {
        logger.LogInformation("Generating exercise plan for pathology: {Pathology}", request.Pathology);

        // Validate request
        if (string.IsNullOrWhiteSpace(request.Pathology))
        {
            return Results.BadRequest(new PlanGenerationResponse
            {
                Success = false,
                Message = "Pathology is required"
            });
        }

        // Generate the exercise plan using AI
        var plan = await aiService.GenerateExercisePlanAsync(request);

        // Generate PDF
        var pdfBytes = await pdfService.GeneratePdfAsync(plan);

        // Upload to blob storage
        var pdfUrl = await blobService.UploadPdfAsync(plan.Id, pdfBytes);
        plan.PdfUrl = pdfUrl;

        // Store plan in memory (in production, save to database)
        planStore[plan.Id] = plan;

        logger.LogInformation("Exercise plan generated successfully: {PlanId}", plan.Id);

        return Results.Ok(new PlanGenerationResponse
        {
            Success = true,
            Plan = plan,
            Message = "Exercise plan generated successfully"
        });
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Error generating exercise plan");
        return Results.Problem(
            title: "Error generating exercise plan",
            detail: ex.Message,
            statusCode: 500
        );
    }
})
.WithName("GenerateExercisePlan");

// Get exercise plan by ID endpoint
app.MapGet("/api/plans/{id}", (
    [FromRoute] string id,
    [FromServices] Dictionary<string, ExercisePlan> planStore,
    ILogger<Program> logger) =>
{
    try
    {
        if (planStore.TryGetValue(id, out var plan))
        {
            return Results.Ok(plan);
        }

        logger.LogWarning("Plan not found: {PlanId}", id);
        return Results.NotFound(new { message = $"Plan with ID {id} not found" });
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Error retrieving plan {PlanId}", id);
        return Results.Problem(
            title: "Error retrieving plan",
            detail: ex.Message,
            statusCode: 500
        );
    }
})
.WithName("GetExercisePlan");

// Get all plans endpoint (for listing)
app.MapGet("/api/plans", (
    [FromServices] Dictionary<string, ExercisePlan> planStore) =>
{
    var plans = planStore.Values.OrderByDescending(p => p.CreatedAt).ToList();
    return Results.Ok(plans);
})
.WithName("GetAllPlans");

// Get PDF URL endpoint
app.MapGet("/api/plans/{id}/pdf", async (
    [FromRoute] string id,
    [FromServices] IBlobStorageService blobService,
    [FromServices] Dictionary<string, ExercisePlan> planStore,
    ILogger<Program> logger) =>
{
    try
    {
        if (!planStore.ContainsKey(id))
        {
            return Results.NotFound(new { message = $"Plan with ID {id} not found" });
        }

        var pdfUrl = await blobService.GetPdfUrlAsync(id);
        return Results.Ok(new { url = pdfUrl });
    }
    catch (FileNotFoundException)
    {
        logger.LogWarning("PDF not found for plan: {PlanId}", id);
        return Results.NotFound(new { message = $"PDF not found for plan {id}" });
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Error retrieving PDF for plan {PlanId}", id);
        return Results.Problem(
            title: "Error retrieving PDF",
            detail: ex.Message,
            statusCode: 500
        );
    }
})
.WithName("GetPlanPdf");

// Delete plan endpoint
app.MapDelete("/api/plans/{id}", async (
    [FromRoute] string id,
    [FromServices] IBlobStorageService blobService,
    [FromServices] Dictionary<string, ExercisePlan> planStore,
    ILogger<Program> logger) =>
{
    try
    {
        if (!planStore.Remove(id))
        {
            return Results.NotFound(new { message = $"Plan with ID {id} not found" });
        }

        // Delete PDF from blob storage
        await blobService.DeletePdfAsync(id);

        logger.LogInformation("Plan deleted: {PlanId}", id);
        return Results.Ok(new { message = "Plan deleted successfully" });
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Error deleting plan {PlanId}", id);
        return Results.Problem(
            title: "Error deleting plan",
            detail: ex.Message,
            statusCode: 500
        );
    }
})
.WithName("DeletePlan");

app.Run();

// Make the Program class accessible for integration tests
public partial class Program { }
