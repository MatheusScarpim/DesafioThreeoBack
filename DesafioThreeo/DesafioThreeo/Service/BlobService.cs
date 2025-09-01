using Azure.Storage.Blobs;
using DesafioThreeo.Service;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using System.Text.Json;

public class BlobService : IBlobService
{
    private readonly BlobContainerClient _containerClient;

    public BlobService(BlobContainerClient containerClient)
    {
        _containerClient = containerClient;
    }

    public async Task<string> UploadFileAsync(IFormFile file)
    {
        var blobClient = _containerClient.GetBlobClient(file.FileName);

        using var stream = file.OpenReadStream();
        await blobClient.UploadAsync(stream, overwrite: true);

        return file.FileName; 
    }
}