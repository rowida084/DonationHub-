using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Application.Features.Categories.DTOs
{
    public class CreateCategoryRequest
    {
        [Required]
        [MaxLength(100)]
        public string NameAr {  get; set; }=string.Empty;
        public string? DescriptionAr { get; set; } 
        [Required]
        [MaxLength(100)]
        public string NameEn { get; set; } = string.Empty;
        public string? DescriptionEn { get; set; }
    }
}
