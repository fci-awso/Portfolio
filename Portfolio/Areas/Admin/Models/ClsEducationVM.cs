using Domains;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Portfolio.Areas.Admin.Models
{
    public class ClsEducationVM
    {
        public Tbeducation Education { get; set; }
        public List<Tbeducation> EducationList { get; set; }
    }
}
