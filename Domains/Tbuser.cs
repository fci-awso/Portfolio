using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Domains
{
    public partial class Tbuser
    {
        [ValidateNever]
        public int UserId { get; set; }
        [Required(ErrorMessage = "please enter username")]
        [MaxLength(50, ErrorMessage = "only 50 characters are allowed")]
        public string Username { get; set; }
        [Required(ErrorMessage = "please enter password")]
        [MaxLength(50, ErrorMessage = "only 50 characters are allowed")]
        public string Password { get; set; }
    }
}
