using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using SecureStorage.Application.Dtos;
using SecureStorage.Application.Interfaces.Document;
using SecureStorage.Application.Interfaces.File;
using SecureStorage.Application.Interfaces.Storage;

namespace SecureStorage.Api.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class FileController : ControllerBase
    {
        private readonly IDocumentService _documentService;
        private readonly IStorageService _storageService;
        private readonly IFileService _fileService;
        public FileController(IDocumentService documentService, IStorageService storageService, IFileService fileService)
        {
            _documentService = documentService;
            _storageService = storageService;
            _fileService = fileService;
        }
        [HttpPost("upload-read")]
        public async Task<IActionResult> UploadAndRead([FromForm] IFormFile file)
        {
            var fileObj = new FileDto();
            fileObj.FileName = file.FileName;
            fileObj.ContentType = file.ContentType;
            fileObj.Content = file.OpenReadStream();
            var result = await _documentService.ExtractText(fileObj);
            return Ok(result);
        }
        [HttpPost("upload")]
        public async Task<IActionResult> Upload([FromForm] IFormFile file)
        {
            if (file is null || file.Length == 0) return BadRequest("File is required and cannot be empty");
            var ms = new MemoryStream();
            await file.CopyToAsync(ms);
            var fileBytes = ms.ToArray();

            var stored = await _fileService.UploadAsync(file.FileName, file.ContentType, fileBytes);

            return StatusCode(201, stored);
        }
        [HttpGet("download")]
        public async Task<IActionResult> Download([FromQuery] string id)
        {
            if (String.IsNullOrWhiteSpace(id)) return BadRequest("Id is required");
            var objDownloaded = await _fileService.DownloadAsync(id.Trim());
            if (objDownloaded is null) return NotFound($"Object with Id: {id} not found in the Database");
            return File(objDownloaded.Content, objDownloaded.ContentType, fileDownloadName: objDownloaded.FileName);
        }
        [HttpDelete("delete")]
        public async Task<IActionResult> Delete([FromQuery] string id)
        {
            if (String.IsNullOrWhiteSpace(id)) return BadRequest("Id is required");
            var result = await _fileService.DeleteAsync(id.Trim());
            if (!result) return NotFound($"Object with Id: {id} not found in the Database");
            return Ok($"Object with Id: {id} Deleted");
        }
    }
}
