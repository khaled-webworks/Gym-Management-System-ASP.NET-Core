using GymSystem.BLL.Services.Interfaces;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymSystem.BLL.Services.Classes
{
    public class AttachmentServices : IAttachmentServices
    {
        public AttachmentServices(ILogger<AttachmentServices> logger,IWebHostEnvironment webHost)
        {
            this.logger = logger;
            this.webHost = webHost;
        }

        private readonly long MaxFileSize = 5 * 1024 * 1024;
        private readonly string[] _AllowedExtentions = { ".jpg", ".png", ".jpeg" };
        private readonly ILogger<AttachmentServices> logger;
        private readonly IWebHostEnvironment webHost;

        public bool Delete(string FileName, string FolderName)
        {
           if(string.IsNullOrEmpty(FileName) || string.IsNullOrEmpty(FolderName)) return false;

            try
            {
                var fullPath = Path.Combine(webHost.WebRootPath, FolderName ,FileName);
                if (!File.Exists(fullPath)) return false;
                File.Delete(fullPath);
                return true;
            }
            catch(Exception ex)
            {
                logger.LogError(ex, "Failed To Delete The Attachment");
                return false;

            }
        }

        public (Stream stream, string ContentType)? GetFile(string FileName, string FolderName)
        {
            throw new NotImplementedException();
        }

        public async Task<string?> UploadAsync(Stream Filestream, string FileName, string FolderName, CancellationToken ct = default)
        {
            if (Filestream is null || !Filestream.CanRead) return null;

            if (Filestream.Length == 0) return null;

            if(Filestream.Length > MaxFileSize)
            {
                logger.LogWarning("Rejected File Too Large");
                return null;
            }

            var Extention = Path.GetExtension(FileName).ToLowerInvariant();

            if(string.IsNullOrEmpty(Extention) || !_AllowedExtentions.Contains(Extention))
            {
                logger.LogWarning("Rejected Wrong Extention File");
                return null;
            }

            var UploadedFolder = Path.Combine(webHost.WebRootPath, FolderName);
            Directory.CreateDirectory(UploadedFolder);

            var StoredFileName = $"{Guid.NewGuid()}{Extention}";

            var FilePath = Path.Combine(UploadedFolder, StoredFileName);

            try
            {
                await using var fs = new FileStream(FilePath, FileMode.CreateNew, FileAccess.Write, FileShare.None);
                await Filestream.CopyToAsync(fs);
                return StoredFileName;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed To Upload File");
                return null;
            }
        }
    }
}
