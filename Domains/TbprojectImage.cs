using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Domains
{
    public partial class TbprojectImage
    {
        [Required(ErrorMessage = "please enter choose the project")]
        [Range(1, int.MaxValue, ErrorMessage = "please choose the project")]
        public int ProjectId { get; set; }
        [Required(ErrorMessage = "please choose your image")]
        [MaxLength(500, ErrorMessage = "only 500 characters are allowed")]
        public string ProjectImage { get; set; }

        public virtual Tbproject Project { get; set; }
    }
}
