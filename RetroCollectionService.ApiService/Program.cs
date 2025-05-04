using RetroCollectionService.ApiService;

var builder = WebApplication.CreateBuilder(args);

// Add service defaults & Aspire client integrations.
builder.AddServiceDefaults();

//https://localhost:8081/_explorer/index.html
// http://127.0.0.1:49801/
builder.AddCosmosDbContext<RetroCollectionDbContext>("cosmos", "RetroCollection");
builder.AddAzureBlobClient("images");

// Add services to the container.
builder.Services.AddProblemDetails();

builder.Services.AddControllers();

var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseExceptionHandler();

app.UseHttpsRedirection();
app.UseAuthorization();
#if DEBUG
app.MapControllers().AllowAnonymous();
#else
app.MapControllers();
#endif

app.MapDefaultEndpoints();

app.Run();
