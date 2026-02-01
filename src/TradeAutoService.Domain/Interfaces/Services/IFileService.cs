using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;


namespace TradeAutoService.Domain.Interfaces.Services
{
    public interface IFileService
    {
        Task<string> SaveFileAsync(IFormFile file, string folderPath);
        Task<byte[]> ReadFileAsync(string filePath);
        bool DeleteFile(string filePath);
        Task<string> SaveImportFileAsync(IFormFile file);
        Task<Stream> GetFileStreamAsync(string filePath);
        string GetContentType(string fileName);
        bool FileExists(string filePath);
    }
}
