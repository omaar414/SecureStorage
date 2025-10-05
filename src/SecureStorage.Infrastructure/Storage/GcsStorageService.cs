using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Google;
using Google.Apis.Auth.OAuth2;
using Google.Cloud.Storage.V1;
using SecureStorage.Application.Dtos;
using SecureStorage.Application.Interfaces.Storage;

namespace SecureStorage.Infrastructure.Storage
{
    public sealed class GcsStorageService : IStorageService
    {
        private readonly StorageClient _client;
        private readonly string _bucket;
        
        public GcsStorageService(GoogleCredential credential, string bucketName)
        {
            _client = StorageClient.Create(credential);
            _bucket = bucketName;
            
        }

        public async Task<StoredObjectDto> UploadAsync(string fileName, string contentType, byte[] content, CancellationToken ct)
        {
            var id = Guid.NewGuid();
            var objName = $"upload/{id}/{fileName}";
            using var stream = new MemoryStream(content);
            var obj = await _client.UploadObjectAsync(_bucket, objName, contentType, stream, cancellationToken: ct);

            
            return new StoredObjectDto
            {
                Id = id,
                Location = objName,
                ContentType = contentType,
                Length = content.Length
            };


        }
        public async Task<ObjDownloadedDto> DownloadAsync(string objName, CancellationToken ct)
        {
            if (String.IsNullOrWhiteSpace(objName)) throw new ArgumentException("Object name is required", nameof(objName));
            using var ms = new MemoryStream();

            try
            {
                var obj = await _client.DownloadObjectAsync(_bucket, objName, ms, cancellationToken: ct);
                return new ObjDownloadedDto
                {
                    FileName = Path.GetFileName(obj.Name),
                    Content = ms.ToArray(),
                    ContentType = obj.ContentType,
                };
            }
            catch (GoogleApiException ex) when (ex.HttpStatusCode == HttpStatusCode.NotFound)
            {
                throw new FileNotFoundException($"Object '{objName}' not found in {_bucket}.", objName, ex);
            }
            catch (GoogleApiException ex) when (ex.HttpStatusCode == HttpStatusCode.Forbidden)
            {
                // Sin permisos
                throw new UnauthorizedAccessException("Access to the object is forbidden.", ex);
            }
            catch (GoogleApiException ex)
            {
                // Otros errores de la API de Google => conflicto, precondiciones, etc.
                throw new InvalidOperationException($"GCS error: {ex.Message}", ex);
            }
            catch (IOException ex)
            {
                // Problema con el stream/red
                throw new IOException("Failed while reading/writing the object stream.", ex);
            }
        }

        public async Task DeleteAsync(string objName, CancellationToken ct = default)
        {
            if (String.IsNullOrWhiteSpace(objName)) throw new ArgumentException("Object name is required", nameof(objName));

            try
            {
                await _client.DeleteObjectAsync(_bucket, objName, cancellationToken: ct);
            }
            catch (GoogleApiException ex) when (ex.HttpStatusCode == HttpStatusCode.NotFound)
            {
                throw new FileNotFoundException($"Object '{objName}' not found in {_bucket}.", objName, ex);
            }
            catch (GoogleApiException ex) when (ex.HttpStatusCode == HttpStatusCode.Forbidden)
            {
                // Sin permisos
                throw new UnauthorizedAccessException("Access to the object is forbidden.", ex);
            }
            catch (GoogleApiException ex)
            {
                // Otros errores de la API de Google => conflicto, precondiciones, etc.
                throw new InvalidOperationException($"GCS error: {ex.Message}", ex);
            }
            catch (IOException ex)
            {
                // Problema con el stream/red
                throw new IOException("Failed while reading/writing the object stream.", ex);
            }
        }
    }

}