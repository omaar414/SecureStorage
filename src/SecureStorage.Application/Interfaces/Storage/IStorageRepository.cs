using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SecureStorage.Application.Entities;


namespace SecureStorage.Application.Interfaces.Storage
{
    public interface IStorageRepository
    {
        Task AddAsync(StoredObject entity, CancellationToken ct = default);
        Task<StoredObject?> GetByIdAsync(string id, CancellationToken ct = default);
        Task DeleteAsync(StoredObject entity, CancellationToken ct = default);
    }
}