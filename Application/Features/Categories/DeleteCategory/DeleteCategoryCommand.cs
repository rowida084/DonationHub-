using Application.Common;
using MediatR;

namespace Application.Features.Categories.DeleteCategory
{

    public record DeleteCategoryCommand(Guid Id) : IRequest<ResultOfT<bool>>
    {
    }
}
