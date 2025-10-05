using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SecureStorage.Application.Dtos
{
    public sealed class DocumentTextResultDto
    {
        
        public string FileName { get; set; } = string.Empty;
        public string ContentType { get; set; } = string.Empty;
        public int Pages { get; set; }
        public List<string> Content { get; set; } = [];
    
    }
}