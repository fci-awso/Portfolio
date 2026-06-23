using BL.Utilities;
using Domains;
using Microsoft.AspNetCore.Http;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL
{
    public interface IProjectService
    {
        List<Tbproject> GetAll();
        List<TbprojectImage> GetProjectImages(int projectId);
        Tbproject GetById(int projectId);
        Task<string> Save(Tbproject Project, IFormFile ProjectImage, string OldProjectImage);
        string Delete(int projectId);

        Task<string> Save(int projectId, List<IFormFile> ProjectImages);
        string Delete(int projectId, string imageName);

        string GetImageName(int projectId);
        string RemoveImage(int projectId);
        public string DeleteImage(int projectId);
    }
    public class ClsProject : IProjectService
    {
        PortfolioContext ctx;
        IConfiguration config;
        public ClsProject(PortfolioContext context, IConfiguration configuration)
        {
            ctx = context;
            config = configuration;
        }



        public List<Tbproject> GetAll()
        {
            try
            {
                return ctx.Tbprojects.Include(a => a.Field).ToList();
            }
            catch (Exception)
            {
                return new List<Tbproject>();
            }
        }
        public List<TbprojectImage> GetProjectImages(int projectId)
        {
            try
            {
                return ctx.TbprojectImages.Include(a => a.Project).Include(a => a.Project.Field).Where(a => a.ProjectId == projectId).OrderByDescending(a => a.ProjectId).ToList();
            }
            catch (Exception)
            {
                return new List<TbprojectImage>();
            }
        }
        public Tbproject GetById(int id)
        {
            try
            {
                return GetAll().Where(a => a.ProjectId == id).FirstOrDefault();
            }
            catch (Exception)
            {
                return new Tbproject();
            }
        }
        public async Task<string> Save(Tbproject project, IFormFile ProjectImage, string OldProjectImage)
        {
            try
            {
                string FolderName = General.DefaultProjectFolderName;
                string[] imageExtensions = { ".jpg", ".jpeg", ".png", ".gif", ".bmp" };


                string ImageName = await Helper.SaveImage(ProjectImage, OldProjectImage, FolderName);
                if (ProjectImage == null || ProjectImage.Length <= 0)
                {
                    if (!File.Exists(@"wwwroot\Uploads\" + FolderName + "\\" + OldProjectImage))
                        project.ProjectImage = General.DefaultProjectImageName;
                    else
                        project.ProjectImage = OldProjectImage;
                }
                else
                {
                    string extension = Path.GetExtension(ProjectImage.FileName)?.ToLowerInvariant();
                    if (!imageExtensions.Any(ext => ext.Equals(extension)))
                        project.ProjectImage = OldProjectImage;
                    else project.ProjectImage = ImageName;
                }


                if (project.ProjectId == 0)
                {
                    if (project.ProjectEndDate == null) project.ProjectPresent = true;

                    ctx.Add<Tbproject>(project);
                    ctx.SaveChanges();
                }
                else
                {
                    if (project.ProjectEndDate == null) project.ProjectPresent = true;

                    ctx.Entry(project).State = EntityState.Modified;
                    ctx.SaveChanges();
                }
                return "";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }
        public string Delete(int projectId)
        {
            try
            {
                DeleteImage(projectId);

                ctx.Tbprojects.Remove(GetById(projectId));
                ctx.SaveChanges();
                return "";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public async Task<string> Save(int projectId, List<IFormFile> ProjectImages)
        {
            try
            {
                foreach (var file in ProjectImages)
                {
                    string ImageName = await Helper.SaveImage(file, "", General.DefaultProjectFolderName);

                    SqlConnection con = new SqlConnection(config.GetConnectionString("DefaultConnection"));
                    SqlCommand cmd = new SqlCommand("insert into TBProjectImage values(@ProjectId, @ImageName)", con);
                    cmd.Parameters.AddWithValue("@ProjectId", projectId);
                    cmd.Parameters.AddWithValue("@ImageName", ImageName);
                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();
                }

                return "";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }
        public string Delete(int projectId, string imageName)
        {
            try
            {
                TbprojectImage image = ctx.TbprojectImages.FirstOrDefault(a => a.ProjectId == projectId && a.ProjectImage == imageName);

                if (image != null)
                {
                    string ProjectImage = image.ProjectImage;
                    if (File.Exists(@"wwwroot\Uploads\" + General.DefaultProjectFolderName + "\\" + ProjectImage))
                        File.Delete(@"wwwroot\Uploads\" + General.DefaultProjectFolderName + "\\" + ProjectImage);

                    SqlConnection con = new SqlConnection(config.GetConnectionString("DefaultConnection"));
                    SqlCommand cmd = new SqlCommand("delete from TBProjectImage where ProjectId='" + projectId + "' and ProjectImage='" + imageName + "'", con);
                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();
                }

                return "";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public string GetImageName(int projectId)
        {
            try
            {
                Tbproject project = ctx.Tbprojects.FirstOrDefault(a => a.ProjectId == projectId);
                if (project != null) return project.ProjectImage;
                else return "";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }
        public string RemoveImage(int projectId)
        {
            try
            {
                DeleteImage(projectId);

                Tbproject project = ctx.Tbprojects.FirstOrDefault(a => a.ProjectId == projectId);
                project.ProjectImage = General.DefaultProjectImageName;

                ctx.Entry(project).State = EntityState.Modified;
                ctx.SaveChanges();

                return "";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }
        public string DeleteImage(int projectId)
        {
            try
            {
                string ProjectImage = GetImageName(projectId);

                if (File.Exists(@"wwwroot\Uploads\" + General.DefaultProjectFolderName + "\\" + ProjectImage))
                    File.Delete(@"wwwroot\Uploads\" + General.DefaultProjectFolderName + "\\" + ProjectImage);
                return "";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }
    }
}
