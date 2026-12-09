using Application.Common;
using Application.Features.Categories.DTOs;
using MediatR;

namespace Application.Features.Categories.GetCategoryById
{
    public record GetCategoryByIdQuery(Guid id) : IRequest<ResultOfT<CategoryResponse>>
    {

    }
}
