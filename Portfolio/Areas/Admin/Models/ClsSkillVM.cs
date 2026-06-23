using Domains;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Portfolio.Areas.Admin.Models
{
    public class ClsSkillVM
    {
        public Tbskill Skill { get; set; }
        public List<Tbskill> SkillList { get; set; }
    }
}
