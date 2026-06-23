using Domains;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL
{
    public interface IUserService
    {
        List<Tbuser> GetAll();
        Tbuser GetById(int userId);
        string Save(Tbuser user);
        string Delete(int userId);
    }
    public class ClsUser : IUserService
    {
        PortfolioContext ctx;
        public ClsUser(PortfolioContext context)
        {
            ctx = context;
        }



        public List<Tbuser> GetAll()
        {
            try
            {
                return ctx.Tbusers.ToList();
            }
            catch (Exception)
            {
                return new List<Tbuser>();
            }
        }
        public Tbuser GetById(int userId)
        {
            try
            {
                return GetAll().Where(a => a.UserId == userId).FirstOrDefault();
            }
            catch (Exception)
            {
                return new Tbuser();
            }
        }
        public string Save(Tbuser user)
        {
            try
            {
                if (user.UserId == 0)
                {
                    ctx.Add<Tbuser>(user);
                    ctx.SaveChanges();
                }
                else
                {
                    ctx.Entry(user).State = EntityState.Modified;
                    ctx.SaveChanges();
                }
                return "";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }
        public string Delete(int userId)
        {
            try
            {
                ctx.Tbusers.Remove(GetById(userId));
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
