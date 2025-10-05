using DotNetEnv;
using Google.Apis.Auth.OAuth2;
using Microsoft.EntityFrameworkCore;
using SecureStorage.Api.Middleware;
using SecureStorage.Application.Interfaces.Document;
using SecureStorage.Application.Interfaces.File;
using SecureStorage.Application.Interfaces.Storage;
using SecureStorage.Application.Services;
using SecureStorage.Infrastructure.Persistence;
using SecureStorage.Infrastructure.Storage;

var builder = WebApplication.CreateBuilder(args);

Env.Load();

var GoogleCredentialPath = Environment.GetEnvironmentVariable("GOOGLE_APPLICATION_CREDENTIALS");
var bucketName = Environment.GetEnvironmentVariable("GCS_BUCKET_NAME");

var connectionString = Environment.GetEnvironmentVariable("DB_CONNECTION");

if (string.IsNullOrWhiteSpace(GoogleCredentialPath)) throw new InvalidOperationException("Missing env variable: GOOGLE_APPLICATION_CREDENTIALS");
if (string.IsNullOrWhiteSpace(bucketName)) throw new InvalidOperationException("Missing env variable: GCS_BUCKET_NAME");
if (string.IsNullOrWhiteSpace(connectionString)) throw new InvalidOperationException("Missing env variable: DB_CONNECTION");

builder.Services.AddDbContext<AppDbContext>(options => options.UseNpgsql(connectionString));

GoogleCredential gcpCredential = GoogleCredential.FromFile(GoogleCredentialPath);

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddControllers();

builder.Services.AddScoped<IDocumentService, DocumentService>();
builder.Services.AddScoped<IStorageRepository, StorageRepository>();
builder.Services.AddScoped<IFileService, FileService>();
builder.Services.AddSingleton<IStorageService>(sp => new GcsStorageService(gcpCredential, bucketName));


/*
builder.Services.AddScoped<IFileStorage>(sp =>
{
    return new GcsFileStorage()
});
*/

var app = builder.Build();

app.UseMiddleware<ErrorHandlingMiddleware>();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapControllers();

app.MapGet("/Tell", () => Results.Ok("Hello World"));

app.Run();

