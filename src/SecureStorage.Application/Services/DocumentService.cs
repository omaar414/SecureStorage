using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SecureStorage.Application.Dtos;
using SecureStorage.Application.Interfaces.Document;
using UglyToad.PdfPig;
using UglyToad.PdfPig.Content;

namespace SecureStorage.Application.Services
{
    public sealed class DocumentService : IDocumentService
    {
        public async Task<DocumentTextResultDto> ExtractText(FileDto file)
        {
            if (file == null) throw new ArgumentNullException(nameof(file));

            var result = new DocumentTextResultDto();
            result.FileName = file.FileName;
            result.ContentType = file.ContentType;
            using var pdf = PdfDocument.Open(file.Content);

            foreach (Page page in pdf.GetPages())
            {
                result.Content.Add(page.Text);
            }

            result.Pages = result.Content.Count();
            return await Task.FromResult(result);
        }
    }
}