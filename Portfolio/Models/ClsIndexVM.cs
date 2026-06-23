using Domains;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Portfolio.Models
{
    public class ClsIndexVM
    {
        public List<Tbskill> SkillListGroup1 { get; set; }
        public List<Tbskill> SkillListGroup2 { get; set; }
        public List<Tbeducation> EducationList { get; set; }
        public List<Tbexperience> ExperienceList { get; set; }
        public List<TbexperienceDetail> ExperienceDetailList { get; set; }
        public List<Tbfield> FieldList { get; set; }
        public List<Tbproject> ProjectList { get; set; }
        public List<Tbservice> ServiceList { get; set; }
        public Tbabout About { get; set; }
        public Tbcontact Contact { get; set; }
        public Tbsetting Setting { get; set; }
        public int ProjectCount { get; set; }
        public int TotalWorkHour { get; set; }
    }
}
