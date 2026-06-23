using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Domains
{
    public partial class Tbabout
    {
        [ValidateNever]
        public int Id { get; set; }
        [Required(ErrorMessage = "please enter details")]
        public string Details { get; set; }
        [Required(ErrorMessage = "please enter job title")]
        [MaxLength(250, ErrorMessage = "only 250 characters are allowed")]
        public string JobTitle { get; set; }
        [MaxLength(500, ErrorMessage = "only 500 characters are allowed")]
        public string JobDetails { get; set; }
        [Required(ErrorMessage = "please enter birth date")]
        public DateTime BirthDate { get; set; }
        [Required(ErrorMessage = "please enter degree")]
        [MaxLength(50, ErrorMessage = "only 50 characters are allowed")]
        public string Degree { get; set; }
        [Required(ErrorMessage = "please enter phone")]
        [MaxLength(50, ErrorMessage = "only 50 characters are allowed")]
        public string Phone { get; set; }
        [Required(ErrorMessage = "please enter email")]
        [MaxLength(50, ErrorMessage = "only 50 characters are allowed")]
        public string Email { get; set; }
        [Required(ErrorMessage = "please enter city")]
        [MaxLength(50, ErrorMessage = "only 50 characters are allowed")]
        public string City { get; set; }
        [Required(ErrorMessage = "please enter freelance option")]
        public bool Freelance { get; set; }
    }
}
