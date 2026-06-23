using Domains;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Portfolio.Areas.Admin.Models
{
    public class ClsServiceVM
    {
        public Tbservice Service { get; set; }
        public List<Tbservice> ServiceList { get; set; }
    }
}
