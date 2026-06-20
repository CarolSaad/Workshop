using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace LMS.BLL.Helper
{
    public static class FileUploader
    {
        public static async Task<string> UploadAsync(IFormFile file, string folder)
        {
            string directory = Directory.GetCurrentDirectory() + "/wwwroot/" + folder;
            string fileName = Guid.NewGuid() + Path.GetFileName(file.FileName);
            string path = Path.Combine(directory, fileName);

            using (var stream = new FileStream(path, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }
            return fileName;
        }
    }
}
