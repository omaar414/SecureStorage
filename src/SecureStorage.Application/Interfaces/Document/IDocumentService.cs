using SecureStorage.Application.Dtos;


namespace SecureStorage.Application.Interfaces.Document
{
    public interface IDocumentService
    {
        Task<DocumentTextResultDto> ExtractText(FileDto file);
    }
}