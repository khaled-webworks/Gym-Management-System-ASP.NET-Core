using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymSystem.BLL.Services.Interfaces
{
    public interface IAttachmentServices
    {
        Task<string?> UploadAsync(Stream Filestream, string FileName , string FolderName, CancellationToken ct = default);
        bool Delete(string FileName,string FolderName);
        (Stream stream ,string ContentType)? GetFile(string FileName,string FolderName);
    }
}
