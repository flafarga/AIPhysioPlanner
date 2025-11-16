using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Azure.Storage.Sas;

namespace AIPhysioPlanner.Backend.Services;

public class BlobStorageService : IBlobStorageService
{
    private readonly BlobServiceClient _blobServiceClient;
    private readonly string _containerName;
    private readonly ILogger<BlobStorageService> _logger;

    public BlobStorageService(
        BlobServiceClient blobServiceClient,
        IConfiguration configuration,
        ILogger<BlobStorageService> logger)
    {
        _blobServiceClient = blobServiceClient;
        _containerName = configuration["AzureBlobStorage:ContainerName"]
            ?? throw new InvalidOperationException("AzureBlobStorage:ContainerName not configured");
        _logger = logger;
    }

    public async Task<string> UploadPdfAsync(string planId, byte[] pdfBytes)
    {
        try
        {
            var containerClient = _blobServiceClient.GetBlobContainerClient(_containerName);

            // Create container if it doesn't exist
            await containerClient.CreateIfNotExistsAsync(PublicAccessType.None);

            var blobName = $"plans/{planId}.pdf";
            var blobClient = containerClient.GetBlobClient(blobName);

            using var stream = new MemoryStream(pdfBytes);
            var uploadOptions = new BlobUploadOptions
            {
                HttpHeaders = new BlobHttpHeaders
                {
                    ContentType = "application/pdf"
                }
            };
            await blobClient.UploadAsync(stream, uploadOptions);

            _logger.LogInformation("PDF uploaded successfully for plan {PlanId}", planId);

            // Generate SAS URL with 7-day expiration
            var sasUrl = GenerateSasUrl(blobClient);
            return sasUrl;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error uploading PDF for plan {PlanId}", planId);
            throw;
        }
    }

    public async Task<string> GetPdfUrlAsync(string planId)
    {
        try
        {
            var containerClient = _blobServiceClient.GetBlobContainerClient(_containerName);
            var blobName = $"plans/{planId}.pdf";
            var blobClient = containerClient.GetBlobClient(blobName);

            var exists = await blobClient.ExistsAsync();
            if (!exists)
            {
                throw new FileNotFoundException($"PDF not found for plan {planId}");
            }

            return GenerateSasUrl(blobClient);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting PDF URL for plan {PlanId}", planId);
            throw;
        }
    }

    public async Task<bool> DeletePdfAsync(string planId)
    {
        try
        {
            var containerClient = _blobServiceClient.GetBlobContainerClient(_containerName);
            var blobName = $"plans/{planId}.pdf";
            var blobClient = containerClient.GetBlobClient(blobName);

            var result = await blobClient.DeleteIfExistsAsync();

            if (result)
            {
                _logger.LogInformation("PDF deleted successfully for plan {PlanId}", planId);
            }

            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting PDF for plan {PlanId}", planId);
            throw;
        }
    }

    private string GenerateSasUrl(BlobClient blobClient)
    {
        // Check if the blob client can generate SAS tokens
        if (!blobClient.CanGenerateSasUri)
        {
            _logger.LogWarning("BlobClient cannot generate SAS URI. Returning URI without SAS token.");
            return blobClient.Uri.ToString();
        }

        var sasBuilder = new BlobSasBuilder
        {
            BlobContainerName = _containerName,
            BlobName = blobClient.Name,
            Resource = "b",
            StartsOn = DateTimeOffset.UtcNow.AddMinutes(-5),
            ExpiresOn = DateTimeOffset.UtcNow.AddDays(7)
        };

        sasBuilder.SetPermissions(BlobSasPermissions.Read);

        var sasUri = blobClient.GenerateSasUri(sasBuilder);
        return sasUri.ToString();
    }
}
