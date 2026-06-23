using Domains;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL
{
    public interface ISkillService
    {
        List<Tbskill> GetAll();
        Tbskill GetById(int skillId);
        string Save(Tbskill skill);
        string Delete(int skillId);
    }
    public class ClsSkill : ISkillService
    {
        PortfolioContext ctx;
        public ClsSkill(PortfolioContext context)
        {
            ctx = context;
        }



        public List<Tbskill> GetAll()
        {
            try
            {
                return ctx.Tbskills.ToList();
            }
            catch (Exception)
            {
                return new List<Tbskill>();
            }
        }
        public Tbskill GetById(int skillId)
        {
            try
            {
                return GetAll().Where(a => a.SkillId == skillId).FirstOrDefault();
            }
            catch (Exception)
            {
                return new Tbskill();
            }
        }
        public string Save(Tbskill skill)
        {
            try
            {
                if (skill.SkillId == 0)
                {
                    ctx.Add<Tbskill>(skill);
                    ctx.SaveChanges();
                }
                else
                {
                    ctx.Entry(skill).State = EntityState.Modified;
                    ctx.SaveChanges();
                }
                return "";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }
        public string Delete(int skillId)
        {
            try
            {
                ctx.Tbskills.Remove(GetById(skillId));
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
