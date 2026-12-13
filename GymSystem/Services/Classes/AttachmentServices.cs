using GymSystem.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GymSystem.Services.Classes
{
    public class AttachmentServices : IAttachmentServices
    {
        private const long MaxFileSize = 5 * 1024 * 1024;
        private readonly ILogger<AttachmentServices> _logger;
        private readonly IWebHostEnvironment _env;
        private static readonly string[] AllowedExtensions = [".jpg", ".jpeg", ".png"];

        public AttachmentServices(ILogger<AttachmentServices> logger,IWebHostEnvironment env)
        {
            _logger = logger;
            _env = env;
        }

        public async Task<string?> UploadFile(Stream FileStream, string filename, string FolderName, CancellationToken ct = default)
        {
           if(FileStream is null || !FileStream.CanRead || FileStream.Length == 0)
                return null;
            if (FileStream.Length > MaxFileSize)
            {
                _logger.LogWarning($"Reject upload : File Too Large {FileStream.Length} bytes ");
                return null;
            }
                
            var Extension = Path.GetExtension(filename).ToLowerInvariant();
            if (string.IsNullOrEmpty(Extension) || !AllowedExtensions.Contains(Extension))
            {
                return null;
                _logger.LogWarning($"Reject upload :Extensions {Extension} Not Allowed");
            }
            var FolderPath = GetFolderPath(FolderName);
            Directory.CreateDirectory(FolderPath);
            var StoreFileName = $"{Guid.NewGuid()}{Extension}";
            var FilePath = Path.Combine(FolderPath, StoreFileName);
            try
            {
                await using var fs = new FileStream(FilePath, FileMode.CreateNew, FileAccess.Write, FileShare.None);
                await FileStream.CopyToAsync(fs, ct);
                return StoreFileName;
            }catch(Exception ex)
            {
                _logger.LogError(ex, $"Failed To Upload File {filename}");
                return null;
            }
           
        }
        private string GetFolderPath(string FolderName)
        {
            return Path.Combine(_env.ContentRootPath, FolderName);
        }

        public async Task<bool> Delete(string filename, string FolderName)
        {
            if (string.IsNullOrEmpty(filename) || string.IsNullOrEmpty(FolderName))
                return false;
            try
            {
                var FilePath = Path.Combine(GetFolderPath(FolderName),Path.GetFileName(filename));
                if (!File.Exists(FilePath))
                    return false;
                File.Delete(FilePath);
                return true;
            }catch(Exception ex)
            {
                _logger.LogError(ex, "Failed To Delete ");
                return false;

            }
          

        }

        public (Stream FileStream, string ContentType) ?GetFile(string filename, string FolderName)
        {
            if (string.IsNullOrEmpty(filename) || string.IsNullOrEmpty(FolderName))
                return null;            
            var FilePath = Path.Combine(GetFolderPath(FolderName), Path.GetFileName(filename));
            if (!File.Exists(FilePath))
                return null;
            var ContentType = Path.GetExtension(filename).ToLower() switch
            {
                "jpeg" or "jpg" => "image/jpg",

                "png" => "image/png",
                _ => "application/octet-stream"
            };
            var fs = new FileStream(FilePath, FileMode.Open, FileAccess.Read, FileShare.Read);
            return (fs, ContentType);




        }
    }
}
