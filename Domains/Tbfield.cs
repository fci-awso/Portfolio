using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Domains
{
    public partial class Tbfield
    {
        public Tbfield()
        {
            Tbprojects = new HashSet<Tbproject>();
        }

        [ValidateNever]
        public int FieldId { get; set; }
        [Required(ErrorMessage = "please enter field name")]
        [MaxLength(50, ErrorMessage = "only 50 characters are allowed")]
        public string FieldName { get; set; }

        public virtual ICollection<Tbproject> Tbprojects { get; set; }
    }
}
