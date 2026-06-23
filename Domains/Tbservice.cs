using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Domains
{
    public partial class Tbservice
    {
        [ValidateNever]
        public int ServiceId { get; set; }
        [Required(ErrorMessage = "please enter service title")]
        [MaxLength(250, ErrorMessage = "only 250 characters are allowed")]
        public string ServiceTitle { get; set; }
        [Required(ErrorMessage = "please enter service description")]
        [MaxLength(500, ErrorMessage = "only 500 characters are allowed")]
        public string ServiceDescription { get; set; }
        [MaxLength(500, ErrorMessage = "only 500 characters are allowed")]
        public string ServiceImage { get; set; }
    }
}
