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
    public interface IServiceService
    {
        List<Tbservice> GetAll();
        Tbservice GetById(int serviceId);
        Task<string> Save(Tbservice service, IFormFile ServiceImage, string OldServiceImage);
        string Delete(int serviceId);

        string GetImageName(int serviceId);
        string RemoveImage(int serviceId);
        public string DeleteImage(int serviceId);
    }
    public class ClsService : IServiceService
    {
        PortfolioContext ctx;
        public ClsService(PortfolioContext context)
        {
            ctx = context;
        }



        public List<Tbservice> GetAll()
        {
            try
            {
                return ctx.Tbservices.ToList();
            }
            catch (Exception)
            {
                return new List<Tbservice>();
            }
        }
        public Tbservice GetById(int id)
        {
            try
            {
                return GetAll().Where(a => a.ServiceId == id).FirstOrDefault();
            }
            catch (Exception)
            {
                return new Tbservice();
            }
        }
        public async Task<string> Save(Tbservice service, IFormFile ServiceImage, string OldServiceImage)
        {
            try
            {
                string FolderName = General.DefaultServiceFolderName;
                string[] imageExtensions = { ".jpg", ".jpeg", ".png", ".gif", ".bmp" };


                string ImageName = await Helper.SaveImage(ServiceImage, OldServiceImage, FolderName);
                if (ServiceImage == null || ServiceImage.Length <= 0)
                {
                    if (!File.Exists(@"wwwroot\Uploads\" + FolderName + "\\" + OldServiceImage))
                        service.ServiceImage = General.DefaultServiceImageName;
                    else
                        service.ServiceImage = OldServiceImage;
                }
                else
                {
                    string extension = Path.GetExtension(ServiceImage.FileName)?.ToLowerInvariant();
                    if (!imageExtensions.Any(ext => ext.Equals(extension)))
                        service.ServiceImage = OldServiceImage;
                    else service.ServiceImage = ImageName;
                }


                if (service.ServiceId == 0)
                {
                    ctx.Add<Tbservice>(service);
                    ctx.SaveChanges();
                }
                else
                {
                    ctx.Entry(service).State = EntityState.Modified;
                    ctx.SaveChanges();
                }
                return "";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }
        public string Delete(int serviceId)
        {
            try
            {
                ctx.Tbservices.Remove(GetById(serviceId));
                ctx.SaveChanges();
                return "";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public string GetImageName(int serviceId)
        {
            try
            {
                Tbservice service = ctx.Tbservices.FirstOrDefault(a => a.ServiceId == serviceId);
                if (service != null) return service.ServiceImage;
                else return "";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }
        public string RemoveImage(int serviceId)
        {
            try
            {
                DeleteImage(serviceId);

                Tbservice service = ctx.Tbservices.FirstOrDefault(a => a.ServiceId == serviceId);
                service.ServiceImage = General.DefaultServiceImageName;

                ctx.Entry(service).State = EntityState.Modified;
                ctx.SaveChanges();

                return "";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }
        public string DeleteImage(int serviceId)
        {
            try
            {
                string ServiceImage = GetImageName(serviceId);

                if (File.Exists(@"wwwroot\Uploads\" + General.DefaultServiceFolderName + "\\" + ServiceImage))
                    File.Delete(@"wwwroot\Uploads\" + General.DefaultServiceFolderName + "\\" + ServiceImage);
                return "";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }
    }
}
