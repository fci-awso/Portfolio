using Domains;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL
{
    public interface IContactService
    {
        Tbcontact GetAll();
        string Save(Tbcontact Contact);
    }
    public class ClsContact : IContactService
    {
        PortfolioContext ctx;
        public ClsContact(PortfolioContext context)
        {
            ctx = context;
        }



        public Tbcontact GetAll()
        {
            try
            {
                return ctx.Tbcontacts.FirstOrDefault();
            }
            catch
            {
                return new Tbcontact();
            }
        }
        public string Save(Tbcontact Contact)
        {
            try
            {
                ctx.Entry(Contact).State = EntityState.Modified;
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
