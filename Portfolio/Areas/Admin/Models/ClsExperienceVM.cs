using Domains;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Portfolio.Areas.Admin.Models
{
    public class ClsExperienceVM
    {
        public Tbexperience Experience { get; set; }
        public List<Tbexperience> ExperienceList { get; set; }
    }
}
