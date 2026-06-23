using Domains;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Portfolio.Models
{
    public class ClsProjectDetailsVM
    {
        public Tbproject Project { get; set; }
        public List<TbprojectImage> ProjectImages { get; set; }
    }
}
