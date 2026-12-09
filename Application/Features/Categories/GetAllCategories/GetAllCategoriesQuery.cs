using Application.Common;
using Application.Features.Categories.DTOs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Categories.GetAllCategories
{
    public record GetAllCategoriesQuery : IRequest<ResultOfT<List<CategoryResponse>>>
    {
    }
}
