using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Domains
{
    public partial class TbexperienceDetail
    {
        [Required(ErrorMessage = "please choose the experience")]
        [Range(1, int.MaxValue, ErrorMessage = "please choose the experience")]
        public int ExperienceId { get; set; }
        [Required(ErrorMessage = "please enter experience details")]
        public string ExperienceDetails { get; set; }

        public virtual Tbexperience Experience { get; set; }
    }
}
