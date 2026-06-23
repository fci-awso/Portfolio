using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Domains
{
    public partial class Tbeducation
    {
        [ValidateNever]
        public int EducationId { get; set; }
        [Required(ErrorMessage = "please enter education title")]
        [MaxLength(250, ErrorMessage = "only 250 characters are allowed")]
        public string EducationTitle { get; set; }
        [Required(ErrorMessage = "please enter education start date")]
        public DateTime EducationStartDate { get; set; }
        //[Compare("EducationStartDate", ErrorMessage = "start date must be before the end date")]
        public DateTime? EducationEndDate { get; set; }
        [Required(ErrorMessage = "please enter education present")]
        public bool EducationPresent { get; set; }
        [MaxLength(500, ErrorMessage = "only 500 characters are allowed")]
        public string EducationDescription { get; set; }
        public string EducationDetails { get; set; }
    }
}
