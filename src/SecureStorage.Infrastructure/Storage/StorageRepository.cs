using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SecureStorage.Application.Entities;
using SecureStorage.Application.Interfaces.Storage;
using SecureStorage.Infrastructure.Persistence;


namespace SecureStorage.Infrastructure.Storage
{
    public class StorageRepository : IStorageRepository
    {
        private readonly AppDbContext _context;
        public StorageRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task AddAsync(StoredObject entity, CancellationToken ct = default)
        {
            _context.StoredObjects.Add(entity);
            await _context.SaveChangesAsync(ct);
        }

        public async Task DeleteAsync(StoredObject entity, CancellationToken ct = default)
        {
            _context.StoredObjects.Remove(entity);
            await _context.SaveChangesAsync(ct);
        }

        public async Task<StoredObject?> GetByIdAsync(string id, CancellationToken ct = default)
        {
            if (!Guid.TryParse(id, out Guid guid)) return null;

            return await _context.StoredObjects.FirstOrDefaultAsync(o => o.Id == guid, ct);
        }
    }
}