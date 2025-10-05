using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SecureStorage.Application.Entities
{
    public class StoredObject
    {
         public Guid Id { get; set; }
        public string FileName { get; set; } = null!;
        public string Location { get; set; } = null!;
        public string ContentType { get; set; } = null!;
        public long Length { get; set; }
        public DateTimeOffset CreatedAt { get; set; }
    }
}