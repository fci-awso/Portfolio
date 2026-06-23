using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Domains
{
    public partial class Tbcontact
    {
        [ValidateNever]
        public int Id { get; set; }
        [Required(ErrorMessage = "please enter phone")]
        [MaxLength(50, ErrorMessage = "only 50 characters are allowed")]
        public string Phone { get; set; }
        [Required(ErrorMessage = "please enter email")]
        [MaxLength(50, ErrorMessage = "only 50 characters are allowed")]
        public string Email { get; set; }
        [Required(ErrorMessage = "please enter address")]
        [MaxLength(150, ErrorMessage = "only 150 characters are allowed")]
        public string Address { get; set; }
        [MaxLength(500, ErrorMessage = "only 500 characters are allowed")]
        public string Facebook { get; set; }
        [MaxLength(500, ErrorMessage = "only 500 characters are allowed")]
        public string Twitter { get; set; }
        [MaxLength(500, ErrorMessage = "only 500 characters are allowed")]
        public string Instagram { get; set; }
        [MaxLength(500, ErrorMessage = "only 500 characters are allowed")]
        public string Linkedin { get; set; }
        [MaxLength(500, ErrorMessage = "only 500 characters are allowed")]
        public string Gmail { get; set; }
        [MaxLength(500, ErrorMessage = "only 500 characters are allowed")]
        public string YouTube { get; set; }
        [MaxLength(500, ErrorMessage = "only 500 characters are allowed")]
        public string Skype { get; set; }
    }
}
