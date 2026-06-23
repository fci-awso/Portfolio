using Domains;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Portfolio.Areas.Admin.Models
{
    public class ClsExperienceDetailVM
    {
        public Tbexperience Experience { get; set; }
        public List<TbexperienceDetail> ExperienceDetails { get; set; }
    }
}
