using Application.Common;
using Application.Features.Categories.DTOs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Categories.CreateCategory
{
        public record CreateCategoryCommand(string NameAr, string NameEn,
            string? DescriptionAr, string? DescriptionEn) :
         IRequest<ResultOfT<CategoryResponse>>;
}

