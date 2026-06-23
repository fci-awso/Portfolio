using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Domains
{
    public partial class Tbproject
    {
        [ValidateNever]
        public int ProjectId { get; set; }
        [Required(ErrorMessage = "please choose the field name")]
        [Range(1, int.MaxValue, ErrorMessage = "please choose the file name")]
        public int FieldId { get; set; }
        [Required(ErrorMessage = "please enter project title")]
        [MaxLength(250, ErrorMessage = "only 250 characters are allowed")]
        public string ProjectTitle { get; set; }
        [Required(ErrorMessage = "please enter project description")]
        public string ProjectDescription { get; set; }
        [Required(ErrorMessage = "please enter project start date")]
        public DateTime ProjectStartDate { get; set; }
        //[Compare("ProjectStartDate", ErrorMessage = "start date must be before the end date")]
        public DateTime? ProjectEndDate { get; set; }
        [Required(ErrorMessage = "please enter project present")]
        public bool ProjectPresent { get; set; }
        [Required(ErrorMessage = "please enter project work hour")]
        [RegularExpression("^[0-9]+$", ErrorMessage = "please enter a number")]
        [Range(1, 10000, ErrorMessage = "range between 1:10000")]
        public int ProjectWorkHour { get; set; }
        [MaxLength(500, ErrorMessage = "only 500 characters are allowed")]
        public string ProjectImage { get; set; }

        public virtual Tbfield Field { get; set; }
    }
}
