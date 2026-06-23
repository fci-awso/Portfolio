using Domains;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Portfolio.Areas.Admin.Models
{
    public class ClsProjectImagesVM
    {
        public Tbproject Project { get; set; }
        public List<TbprojectImage> ProjectImages { get; set; }
    }
}
