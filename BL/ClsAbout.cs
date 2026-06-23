using Domains;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL
{
    public interface IAboutService
    {
        Tbabout GetAll();
        string Save(Tbabout about);
    }
    public class ClsAbout : IAboutService
    {
        PortfolioContext ctx;
        public ClsAbout(PortfolioContext context)
        {
            ctx = context;
        }



        public Tbabout GetAll()
        {
            try
            {
                return ctx.Tbabouts.FirstOrDefault();
            }
            catch
            {
                return new Tbabout();
            }
        }
        public string Save(Tbabout about)
        {
            try
            {
                ctx.Entry(about).State = EntityState.Modified;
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
