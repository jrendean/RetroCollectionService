using Azure.Core;
using Azure.Provisioning.CosmosDB;
using Azure.Provisioning.Storage;
using Microsoft.Extensions.Hosting;

var builder = DistributedApplication.CreateBuilder(args);

// setup a cosmos db account
var cosmos = builder.AddAzureCosmosDB("cosmos")
    .ConfigureInfrastructure(infra =>
    {
        var cosmosDbAccount =
            infra.GetProvisionableResources()
                .OfType<CosmosDBAccount>()
                .Single();

        cosmosDbAccount.Kind = CosmosDBAccountKind.GlobalDocumentDB;
    });

// setup a storage account
var storage = builder.AddAzureStorage("storage")
    .ConfigureInfrastructure(infra =>
    {
        var storageAccount =
            infra.GetProvisionableResources()
                .OfType<StorageAccount>()
                .Single();

        storageAccount.AccessTier = StorageAccountAccessTier.Cool;
        storageAccount.Sku = new StorageSku { Name = StorageSkuName.StandardLrs};
    });

// run in emulator for dev environment
if (builder.Environment.IsDevelopment())
{
 #pragma warning disable ASPIRECOSMOSDB001
    cosmos.RunAsPreviewEmulator(em => 
    {
        em.WithLifetime(ContainerLifetime.Persistent);
        em.WithDataExplorer();
    });
    storage.RunAsEmulator(em => em.WithLifetime(ContainerLifetime.Persistent));
}

// add cosmos database and container
var db = cosmos.AddCosmosDatabase("RetroCollection");

// add storage blob
var imagesBlob = storage.AddBlobs("images");

// setup api application
var apiService = builder.AddProject<Projects.RetroCollectionService_ApiService>("apiservice")
    .WithExternalHttpEndpoints()
    .WithReference(cosmos)
    .WaitFor(cosmos)
    .WithReference(imagesBlob)
    .WaitFor(imagesBlob);

// setup web application
builder.AddProject<Projects.RetroCollectionService_Web>("webfrontend")
    .WithExternalHttpEndpoints()
    .WithReference(apiService)
    .WaitFor(apiService);

builder.Build().Run();
