using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Application.Features.Categories.DTOs
{
    public class CategoryResponse
    {
        public Guid Id { get; set; }
        public string NameEn {  get; set; }=string.Empty;
        public string? DescriptionEn { get; set; }
        public string NameAr {  get; set; }= string.Empty;
        public string? DescriptionAr { get; set; } 
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
