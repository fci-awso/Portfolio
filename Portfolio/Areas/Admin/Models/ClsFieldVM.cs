using Domains;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Portfolio.Areas.Admin.Models
{
    public class ClsFieldVM
    {
        public Tbfield Field { get; set; }
        public List<Tbfield> FieldList { get; set; }
    }
}
