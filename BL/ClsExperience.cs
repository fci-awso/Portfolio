using Domains;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL
{
    public interface IExperienceService
    {
        List<Tbexperience> GetAll();
        List<TbexperienceDetail> GetExperienceDetails();
        List<TbexperienceDetail> GetExperienceDetails(int experienceId);
        Tbexperience GetById(int experienceId);
        string Save(Tbexperience experience);
        string Delete(int experienceId);

        string Add(int experienceId, string Detail);
        string Edit(int experienceId, string Detail, string oldDetail);
        string Delete(int experienceId, string Detail);
    }
    public class ClsExperience : IExperienceService
    {
        PortfolioContext ctx;
        IConfiguration config;
        public ClsExperience(PortfolioContext context, IConfiguration configuration)
        {
            ctx = context;
            config = configuration;
        }



        public List<Tbexperience> GetAll()
        {
            try
            {
                return ctx.Tbexperiences.ToList();
            }
            catch (Exception)
            {
                return new List<Tbexperience>();
            }
        }
        public List<TbexperienceDetail> GetExperienceDetails()
        {
            try
            {
                return ctx.TbexperienceDetails.ToList();
            }
            catch (Exception)
            {
                return new List<TbexperienceDetail>();
            }
        }
        public List<TbexperienceDetail> GetExperienceDetails(int experienceId)
        {
            try
            {
                return ctx.TbexperienceDetails.Include(a => a.Experience).Where(a => a.ExperienceId == experienceId).ToList();
            }
            catch (Exception)
            {
                return new List<TbexperienceDetail>();
            }
        }
        public Tbexperience GetById(int experienceId)
        {
            try
            {
                return GetAll().Where(a => a.ExperienceId == experienceId).FirstOrDefault();
            }
            catch (Exception)
            {
                return new Tbexperience();
            }
        }
        public string Save(Tbexperience experience)
        {
            try
            {
                if (experience.ExperienceId == 0)
                {
                    if (experience.ExperienceEndDate == null) experience.ExperiencePresent = true;

                    ctx.Add<Tbexperience>(experience);
                    ctx.SaveChanges();
                }
                else
                {
                    if (experience.ExperienceEndDate == null) experience.ExperiencePresent = true;

                    ctx.Entry(experience).State = EntityState.Modified;
                    ctx.SaveChanges();
                }
                return "";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }
        public string Delete(int experienceId)
        {
            try
            {
                ctx.Tbexperiences.Remove(GetById(experienceId));
                ctx.SaveChanges();
                return "";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public string Add(int experienceId, string Detail)
        {
            try
            {
                SqlConnection con = new SqlConnection(config.GetConnectionString("DefaultConnection"));
                SqlCommand cmd = new SqlCommand("insert into TBExperienceDetail values(@ExperienceId, @ExperienceDetails)", con);
                cmd.Parameters.AddWithValue("@ExperienceId", experienceId);
                cmd.Parameters.AddWithValue("@ExperienceDetails", Detail);
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();

                return "";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }
        public string Edit(int experienceId, string Detail, string oldDetail)
        {
            try
            {
                SqlConnection con = new SqlConnection(config.GetConnectionString("DefaultConnection"));
                SqlCommand cmd = new SqlCommand("update TBExperienceDetail set ExperienceDetails='" + Detail + "' where ExperienceId='" + experienceId + "' and ExperienceDetails='" + oldDetail + "'", con);
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();

                return "";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }
        public string Delete(int experienceId, string Detail)
        {
            try
            {
                TbexperienceDetail detail = ctx.TbexperienceDetails.FirstOrDefault(a => a.ExperienceId == experienceId && a.ExperienceDetails == Detail);

                if (detail != null)
                {
                    SqlConnection con = new SqlConnection(config.GetConnectionString("DefaultConnection"));
                    SqlCommand cmd = new SqlCommand("delete from TBExperienceDetail where ExperienceId='" + experienceId + "' and ExperienceDetails='" + Detail + "'", con);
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
    }
}
