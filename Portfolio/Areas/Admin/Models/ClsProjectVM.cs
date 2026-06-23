using Domains;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Portfolio.Areas.Admin.Models
{
    public class ClsProjectVM
    {
        public Tbproject Project { get; set; }
        public List<Tbproject> ProjectList { get; set; }
    }
}
