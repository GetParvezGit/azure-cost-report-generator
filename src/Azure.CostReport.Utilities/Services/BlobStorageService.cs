using Azure;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using System.Text;
using Azure.CostReport.Utilities.Contracts;

namespace Azure.CostReport.Utilities.Services
{
    public class BlobStorageService : IBlobStorageService
    {

        public async Task<Response<BlobContentInfo>?> UploadFileToBlobStorage(string? blobConnectionString, string? containerName, string? fileName, byte[]? fileContents)
        {
            if (string.IsNullOrWhiteSpace(blobConnectionString) ||
                string.IsNullOrWhiteSpace(containerName) ||
                string.IsNullOrWhiteSpace(fileName) ||
                fileContents == null)
            {
                return null;
            }

            BlobContainerClient containerClient = GetBlobContainerClient(blobConnectionString, containerName);

            if (containerClient != null)
            {
                using (var contentStream = new MemoryStream(fileContents))
                {
                    await containerClient.CreateIfNotExistsAsync();

                    BlobClient blobClient = containerClient.GetBlobClient(fileName);
                    var response = await blobClient.UploadAsync(contentStream, overwrite: true);
                  
                    var props = await blobClient.GetPropertiesAsync();
                   
                    return null;
                }
            }
            else
            {
                return null;
            }
        }

        private static BlobContainerClient GetBlobContainerClient(string blobConnectionString, string containerName)
        {
            BlobServiceClient blobServiceClient = new(blobConnectionString);
            BlobContainerClient blobContainerClient = blobServiceClient.GetBlobContainerClient(containerName);
            return blobContainerClient;
        }

    }
}
