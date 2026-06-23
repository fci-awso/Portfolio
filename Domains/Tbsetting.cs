using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Domains
{
    public partial class Tbsetting
    {
        [ValidateNever]
        public int Id { get; set; }
        [Required(ErrorMessage = "please enter full name")]
        [MaxLength(250, ErrorMessage = "only 250 characters are allowed")]
        public string FullName { get; set; }
        [Required(ErrorMessage = "please enter short name")]
        [MaxLength(250, ErrorMessage = "only 250 characters are allowed")]
        public string ShortName { get; set; }
        [Required(ErrorMessage = "please enter website name")]
        [MaxLength(50, ErrorMessage = "only 50 characters are allowed")]
        public string WebsiteName { get; set; }
        [MaxLength(500, ErrorMessage = "only 500 characters are allowed")]
        public string Logo { get; set; }
        [MaxLength(500, ErrorMessage = "only 500 characters are allowed")]
        public string PersonalImage { get; set; }
        [MaxLength(500, ErrorMessage = "only 500 characters are allowed")]
        public string BackgroundImage { get; set; }
        [MaxLength(500, ErrorMessage = "only 500 characters are allowed")]
        public string Cv { get; set; }
    }
}
