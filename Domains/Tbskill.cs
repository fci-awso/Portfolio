using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Domains
{
    public partial class Tbskill
    {
        [ValidateNever]
        public int SkillId { get; set; }
        [Required(ErrorMessage = "please enter skill title")]
        [MaxLength(150, ErrorMessage = "only 150 characters are allowed")]
        public string SkillTitle { get; set; }
        [Required(ErrorMessage = "please enter skill progress")]
        [Range(1, 100, ErrorMessage = "please enter a number between 1 and 100")]
        public int SkillProgress { get; set; }
    }
}
