using Application.Common;
using Application.Features.Categories.DTOs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Categories.UpdateCategory
{
    public record UpdateCategoryCommand(
     Guid Id,
     string NameAr,
     string NameEn,
     string? DescriptionAr,
     string? DescriptionEn)
       : IRequest<ResultOfT<CategoryResponse>>;
    
    }

