using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SecureStorage.Application.Dtos
{
    public sealed class FileDto
    {
        public string FileName { get; set; } = string.Empty;
        public Stream? Content { get; set; } = null;
        public string ContentType { get; set; } = string.Empty;
    }
}