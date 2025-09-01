using Azure.Storage.Blobs;
using DesafioThreeo.Service;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddHttpClient();

builder.Services.AddSingleton(x =>
{
    var configuration = x.GetRequiredService<IConfiguration>();
    var connectionString = configuration["AzureBlobStorage:ConnectionString"];
    var containerName = configuration["AzureBlobStorage:ContainerName"];
    return new BlobContainerClient(connectionString, containerName);
});

builder.Services.AddScoped<IBlobService, BlobService>();
builder.Services.AddScoped<IVectorizationService, VectorizationService>();
builder.Services.AddScoped<IQueryService, QueryService>();

var app = builder.Build();

app.UseCors(policy => policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());

app.MapControllers();

app.Run();
