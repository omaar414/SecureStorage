using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SecureStorage.Application.Dtos;

namespace SecureStorage.Application.Interfaces.Storage
{
    public interface IStorageService
    {
        Task<StoredObjectDto> UploadAsync(string fileName, string contentType, byte[] content, CancellationToken ct = default);
        Task<ObjDownloadedDto> DownloadAsync(string objName, CancellationToken ct = default);
        Task DeleteAsync(string objName, CancellationToken ct = default);
    }
}