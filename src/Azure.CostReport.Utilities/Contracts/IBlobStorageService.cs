using Azure;
using Azure.Storage.Blobs.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Azure.CostReport.Utilities.Contracts
{
    public interface IBlobStorageService
    {
        
        Task<Response<BlobContentInfo>?> UploadFileToBlobStorage(string? blobConnectionString, string containerName, string? fileName, byte[]? fileContents);
    }
}
