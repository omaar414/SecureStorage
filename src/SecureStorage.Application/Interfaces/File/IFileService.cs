using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SecureStorage.Application.Dtos;

namespace SecureStorage.Application.Interfaces.File
{
    public interface IFileService
    {
        Task<StoredObjectDto> UploadAsync(string fileName, string contentType, byte[] content, CancellationToken ct = default);
        Task<ObjDownloadedDto?> DownloadAsync(string id, CancellationToken ct = default);
        Task<bool> DeleteAsync(string id, CancellationToken ct = default);
    }
}