using Domains;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL
{
    public interface IEducationService
    {
        List<Tbeducation> GetAll();
        Tbeducation GetById(int educationId);
        string Save(Tbeducation education);
        string Delete(int educationId);
    }
    public class ClsEducation : IEducationService
    {
        PortfolioContext ctx;
        public ClsEducation(PortfolioContext context)
        {
            ctx = context;
        }



        public List<Tbeducation> GetAll()
        {
            try
            {
                return ctx.Tbeducations.ToList();
            }
            catch (Exception)
            {
                return new List<Tbeducation>();
            }
        }
        public Tbeducation GetById(int educationId)
        {
            try
            {
                return GetAll().Where(a => a.EducationId == educationId).FirstOrDefault();
            }
            catch (Exception)
            {
                return new Tbeducation();
            }
        }
        public string Save(Tbeducation education)
        {
            try
            {
                if (education.EducationId == 0)
                {
                    if (education.EducationEndDate == null) education.EducationPresent = true;

                    ctx.Add<Tbeducation>(education);
                    ctx.SaveChanges();
                }
                else
                {
                    if (education.EducationEndDate == null) education.EducationPresent = true;

                    ctx.Entry(education).State = EntityState.Modified;
                    ctx.SaveChanges();
                }
                return "";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }
        public string Delete(int educationId)
        {
            try
            {
                ctx.Tbeducations.Remove(GetById(educationId));
                ctx.SaveChanges();
                return "";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }
    }
}
