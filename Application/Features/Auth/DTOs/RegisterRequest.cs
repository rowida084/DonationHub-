using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Application.Features.Auth.DTOs
{
    public class RegisterRequest
    {
        [Required]
       public string FullName {  get; set; }=string.Empty;
        [Required]
        [EmailAddress]
        public string Email { get; set; }=string.Empty;
        [Required]
        public string Password { get; set; }=string.Empty;
        [RegularExpression("^(en|ar)$")]
        public string PreferredLanguage { get; set; } = "en";

    }
}
