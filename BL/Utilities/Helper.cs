using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Utilities
{
    public class Helper
    {
        public static async Task<string> SaveImage(IFormFile Image, string OldImage, string FolderName)
        {
            try
            {
                if (Image != null && Image.Length > 0)
                {
                    // check extension file
                    string extension = Path.GetExtension(Image.FileName)?.ToLowerInvariant();
                    if (!string.IsNullOrEmpty(extension))
                    {
                        string[] imageExtensions = { ".jpg", ".jpeg", ".png", ".gif", ".bmp" };
                        if (!imageExtensions.Any(ext => ext.Equals(extension)))
                            return "";
                    }
                    string ImageName = Image.FileName;


                    // delete old file
                    if (File.Exists(@"wwwroot\Uploads\" + FolderName + "\\" + OldImage))
                        File.Delete(@"wwwroot\Uploads\" + FolderName + "\\" + OldImage);

                    // if file name is exists rename the file
                    if (File.Exists(@"wwwroot\Uploads\" + FolderName + "\\" + ImageName))
                        ImageName = Guid.NewGuid().ToString() + extension;


                    var filePaths = Path.Combine(Directory.GetCurrentDirectory(), @"wwwroot\Uploads", FolderName, ImageName);
                    using (var stream = File.Create(filePaths))
                    {
                        await Image.CopyToAsync(stream);
                    }
                    return ImageName;
                }
                else return "";
            }
            catch (Exception)
            {
                return "";
            }
        }
        public static async void SaveImages(List<IFormFile> Images, string FolderName)
        {
            try
            {
                foreach (var file in Images)
                {
                    if (file != null && file.Length > 0)
                    {
                        // check extension file
                        string extension = Path.GetExtension(file.FileName)?.ToLowerInvariant();
                        if (!string.IsNullOrEmpty(extension))
                        {
                            string[] imageExtensions = { ".jpg", ".jpeg", ".png", ".gif", ".bmp" };
                            if (!imageExtensions.Any(ext => ext.Equals(extension)))
                                continue;
                        }
                        string ImageName = file.FileName;


                        // if file name is exists rename the file
                        if (File.Exists(@"wwwroot\Uploads\" + FolderName + "\\" + ImageName))
                            ImageName = Guid.NewGuid().ToString() + extension;


                        var filePaths = Path.Combine(Directory.GetCurrentDirectory(), @"wwwroot\Uploads", FolderName, ImageName);
                        using (var stream = File.Create(filePaths))
                        {
                            await file.CopyToAsync(stream);
                        }
                    }
                }
            }
            catch (Exception)
            {

            }
        }
        public static async Task<string> SaveCVFile(IFormFile File, string OldFile, string FolderName)
        {
            try
            {
                if (File != null && File.Length > 0)
                {
                    // check extension file
                    string extension = Path.GetExtension(File.FileName)?.ToLowerInvariant();
                    if (!string.IsNullOrEmpty(extension))
                    {
                        string[] cvExtensions = { ".pdf", ".docx", ".doc", ".rtf" };
                        if (!cvExtensions.Any(ext => ext.Equals(extension)))
                            return "";
                    }
                    string FileName = File.FileName;


                    // delete old file
                    if (System.IO.File.Exists(@"wwwroot\Uploads\" + FolderName + "\\" + OldFile))
                        System.IO.File.Delete(@"wwwroot\Uploads\" + FolderName + "\\" + OldFile);

                    // if file name is exists rename the file
                    if (System.IO.File.Exists(@"wwwroot\Uploads\" + FolderName + "\\" + FileName))
                        FileName = Guid.NewGuid().ToString() + extension;


                    var filePaths = Path.Combine(Directory.GetCurrentDirectory(), @"wwwroot\Uploads", FolderName, FileName);
                    using (var stream = System.IO.File.Create(filePaths))
                    {
                        await File.CopyToAsync(stream);
                    }
                    return FileName;
                }
                else return "";
            }
            catch (Exception)
            {
                return "";
            }
        }
        public static async void SaveCVFiles(List<IFormFile> Files, string FolderName)
        {
            try
            {
                foreach (var file in Files)
                {
                    if (file != null && file.Length > 0)
                    {
                        // check extension file
                        string extension = Path.GetExtension(file.FileName)?.ToLowerInvariant();
                        if (!string.IsNullOrEmpty(extension))
                        {
                            string[] cvExtensions = { ".pdf", ".docx", ".doc", ".rtf" };
                            if (!cvExtensions.Any(ext => ext.Equals(extension)))
                                return;
                        }
                        string FileName = file.FileName;


                        // if file name is exists rename the file
                        if (File.Exists(@"wwwroot\Uploads\" + FolderName + "\\" + FileName))
                            FileName = Guid.NewGuid().ToString() + extension;


                        var filePaths = Path.Combine(Directory.GetCurrentDirectory(), @"wwwroot\Uploads", FolderName, FileName);
                        using (var stream = File.Create(filePaths))
                        {
                            await file.CopyToAsync(stream);
                        }
                    }
                }
            }
            catch (Exception)
            {

            }
        }
        public static async Task<string> SaveFile(IFormFile File, string OldFile, string FolderName)
        {
            try
            {
                if (File != null && File.Length > 0)
                {
                    string extension = Path.GetExtension(File.FileName)?.ToLowerInvariant();
                    string FileName = File.FileName;


                    // delete old file
                    if (System.IO.File.Exists(@"wwwroot\Uploads\" + FolderName + "\\" + OldFile))
                        System.IO.File.Delete(@"wwwroot\Uploads\" + FolderName + "\\" + OldFile);

                    // if file name is exists rename the file
                    if (System.IO.File.Exists(@"wwwroot\Uploads\" + FolderName + "\\" + FileName))
                        FileName = Guid.NewGuid().ToString() + extension;


                    var filePaths = Path.Combine(Directory.GetCurrentDirectory(), @"wwwroot\Uploads", FolderName, FileName);
                    using (var stream = System.IO.File.Create(filePaths))
                    {
                        await File.CopyToAsync(stream);
                    }
                    return FileName;
                }
                else return "";
            }
            catch (Exception)
            {
                return "";
            }
        }
        public static async void SaveFiles(List<IFormFile> Files, string FolderName)
        {
            try
            {
                foreach (var file in Files)
                {
                    if (file != null && file.Length > 0)
                    {
                        string extension = Path.GetExtension(file.FileName)?.ToLowerInvariant();
                        string FileName = file.FileName;


                        // if file name is exists rename the file
                        if (File.Exists(@"wwwroot\Uploads\" + FolderName + "\\" + FileName))
                            FileName = Guid.NewGuid().ToString() + extension;


                        var filePaths = Path.Combine(Directory.GetCurrentDirectory(), @"wwwroot\Uploads", FolderName, FileName);
                        using (var stream = File.Create(filePaths))
                        {
                            await file.CopyToAsync(stream);
                        }
                    }
                }
            }
            catch (Exception)
            {

            }
        }
    }
}
