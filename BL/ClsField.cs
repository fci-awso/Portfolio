using Domains;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL
{
    public interface IFieldService
    {
        List<Tbfield> GetAll();
        Tbfield GetById(int fieldId);
        string Save(Tbfield field);
        string Delete(int fieldId);
    }
    public class ClsField : IFieldService
    {
        PortfolioContext ctx;
        public ClsField(PortfolioContext context)
        {
            ctx = context;
        }



        public List<Tbfield> GetAll()
        {
            try
            {
                return ctx.Tbfields.ToList();
            }
            catch (Exception)
            {
                return new List<Tbfield>();
            }
        }
        public Tbfield GetById(int fieldId)
        {
            try
            {
                return GetAll().Where(a => a.FieldId == fieldId).FirstOrDefault();
            }
            catch (Exception)
            {
                return new Tbfield();
            }
        }
        public string Save(Tbfield field)
        {
            try
            {
                if (field.FieldId == 0)
                {
                    ctx.Add<Tbfield>(field);
                    ctx.SaveChanges();
                }
                else
                {
                    ctx.Entry(field).State = EntityState.Modified;
                    ctx.SaveChanges();
                }
                return "";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }
        public string Delete(int fieldId)
        {
            try
            {
                ctx.Tbfields.Remove(GetById(fieldId));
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
