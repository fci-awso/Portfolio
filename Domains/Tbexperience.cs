using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Domains
{
    public partial class Tbexperience
    {
        [ValidateNever]
        public int ExperienceId { get; set; }
        [Required(ErrorMessage = "please enter experience title")]
        [MaxLength(250, ErrorMessage = "only 250 characters are allowed")]
        public string ExperienceTitle { get; set; }
        [Required(ErrorMessage = "please enter experience start date")]
        public DateTime ExperienceStartDate { get; set; }
        //[Compare("ExperienceEndDate", ErrorMessage = "start date must be before the end date")]
        public DateTime? ExperienceEndDate { get; set; }
        [Required(ErrorMessage = "please enter experience present")]
        public bool ExperiencePresent { get; set; }
        [MaxLength(500, ErrorMessage = "only 500 characters are allowed")]
        public string ExperienceDescription { get; set; }
    }
}
