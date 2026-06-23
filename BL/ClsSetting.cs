using BL.Utilities;
using Domains;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL
{
    public interface ISettingService
    {
        Tbsetting GetAll();
        Task<string> Save(Tbsetting setting, IFormFile PersonalImage, string OldPersonalImage, IFormFile BackgroundImage, string OldBackgroundImage, IFormFile Logo, string OldLogo, IFormFile File, string OldFile);

        string GetPersonalImage();
        string GetLogo();
        string GetCV();
    }
    public class ClsSetting : ISettingService
    {
        PortfolioContext ctx;
        public ClsSetting(PortfolioContext context)
        {
            ctx = context;
        }



        public Tbsetting GetAll()
        {
            try
            {
                return ctx.Tbsettings.FirstOrDefault();
            }
            catch
            {
                return new Tbsetting();
            }
        }
        public async Task<string> Save(Tbsetting setting, IFormFile PersonalImage, string OldPersonalImage, IFormFile BackgroundImage, string OldBackgroundImage, IFormFile Logo, string OldLogo, IFormFile File, string OldFile)
        {
            try
            {
                string FolderName = General.DefaultSettingFolderName;
                string[] imageExtensions = { ".jpg", ".jpeg", ".png", ".gif", ".bmp" };
                string[] cvExtensions = { ".pdf", ".docx", ".doc", ".rtf" };

                string PersonalImageName=await  Helper.SaveImage(PersonalImage, OldPersonalImage, FolderName);
                if (PersonalImage == null || PersonalImage.Length <= 0)
                {
                    if (!System.IO.File.Exists(@"wwwroot\Uploads\" + FolderName + "\\" + OldPersonalImage))
                        setting.PersonalImage = General.DefaultPersonalImageName;
                    else
                        setting.PersonalImage = OldPersonalImage;
                }
                else
                {
                    string extension = Path.GetExtension(PersonalImage.FileName)?.ToLowerInvariant();
                    if (!imageExtensions.Any(ext => ext.Equals(extension)))
                        setting.PersonalImage = OldPersonalImage;
                    else setting.PersonalImage = PersonalImageName;
                }


                string BackgroundImageName=await Helper.SaveImage(BackgroundImage, OldBackgroundImage, FolderName);
                if (BackgroundImage == null || BackgroundImage.Length <= 0)
                {
                    if (!System.IO.File.Exists(@"wwwroot\Uploads\" + FolderName + "\\" + OldBackgroundImage))
                        setting.BackgroundImage = General.DefaultBackgroundImageName;
                    else
                        setting.BackgroundImage = OldBackgroundImage;
                }
                else
                {
                    string extension = Path.GetExtension(BackgroundImage.FileName)?.ToLowerInvariant();
                    if (!imageExtensions.Any(ext => ext.Equals(extension)))
                        setting.BackgroundImage = OldBackgroundImage;
                    else setting.BackgroundImage = BackgroundImageName;
                }

                string LogoName = await Helper.SaveImage(Logo, OldLogo, FolderName);
                if (Logo == null || Logo.Length <= 0)
                {
                    if (!System.IO.File.Exists(@"wwwroot\Uploads\" + FolderName + "\\" + OldLogo))
                        setting.Logo = General.DefaultLogoName;
                    else
                        setting.Logo = OldLogo;
                }
                else
                {
                    string extension = Path.GetExtension(Logo.FileName)?.ToLowerInvariant();
                    if (!imageExtensions.Any(ext => ext.Equals(extension)))
                        setting.Logo = OldLogo;
                    else setting.Logo = LogoName;
                }

                string FileName = await Helper.SaveCVFile(File, OldFile, FolderName);
                if (File == null || File.Length <= 0)
                {
                    if (!System.IO.File.Exists(@"wwwroot\Uploads\" + FolderName + "\\" + OldFile))
                        setting.Cv = General.DefaultCVFileName;
                    else
                        setting.Cv = OldFile;
                }
                else
                {
                    string extension = Path.GetExtension(File.FileName)?.ToLowerInvariant();
                    if (!cvExtensions.Any(ext => ext.Equals(extension)))
                        setting.Cv = OldFile;
                    else setting.Cv = FileName;
                }


                ctx.Entry(setting).State = EntityState.Modified;
                ctx.SaveChanges();
                return "";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public string GetPersonalImage()
        {
            try
            {
                Tbsetting setting = ctx.Tbsettings.FirstOrDefault();
                if (setting != null) return setting.PersonalImage;
                else return "";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }
        public string GetLogo()
        {
            try
            {
                Tbsetting setting = ctx.Tbsettings.FirstOrDefault();
                if (setting != null) return setting.Logo;
                else return "";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }
        public string GetCV()
        {
            try
            {
                Tbsetting setting = ctx.Tbsettings.FirstOrDefault();
                if (setting != null) return setting.Cv;
                else return "";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }
    }
}
