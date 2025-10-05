using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SecureStorage.Application.Dtos
{
    public sealed class StoredObjectDto
    {
        public required Guid Id { get; set; }
        public required string Location { get; set; } 
        public required string ContentType { get; set; } 
        public required long Length { get; set; }
        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    }
}