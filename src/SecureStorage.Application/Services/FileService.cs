using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Xml.Schema;
using SecureStorage.Application.Dtos;
using SecureStorage.Application.Entities;
using SecureStorage.Application.Interfaces.File;
using SecureStorage.Application.Interfaces.Storage;


namespace SecureStorage.Application.Services
{
    public class FileService : IFileService
    {
        private readonly IStorageService _storageService;
        private readonly IStorageRepository _storageRepository;
        public FileService(IStorageService storageService, IStorageRepository storageRepository)
        {
            _storageService = storageService;
            _storageRepository = storageRepository;
        }

        public async Task<bool> DeleteAsync(string id, CancellationToken ct = default)
        {
            var storedObject = await _storageRepository.GetByIdAsync(id, ct);
            if (storedObject == null) return false;

            await _storageService.DeleteAsync(storedObject.Location, ct);
            await _storageRepository.DeleteAsync(storedObject, ct);
            
            return true;

        }

        public async Task<ObjDownloadedDto?> DownloadAsync(string id, CancellationToken ct = default)
        {
            var storedObject = await _storageRepository.GetByIdAsync(id, ct);
            if (storedObject == null) return null;
            return await _storageService.DownloadAsync(storedObject.Location, ct);
            

        }

        public async Task<StoredObjectDto> UploadAsync(string fileName, string contentType, byte[] content, CancellationToken ct = default)
        {
            var dto = await _storageService.UploadAsync(fileName, contentType, content, ct);
            var entity = new StoredObject
            {
                Id = dto.Id,
                FileName = fileName,
                Location = dto.Location,
                ContentType = contentType,
                Length = dto.Length,
                CreatedAt = dto.CreatedAt
            };
            await _storageRepository.AddAsync(entity);
            return dto;
        }
    }
}