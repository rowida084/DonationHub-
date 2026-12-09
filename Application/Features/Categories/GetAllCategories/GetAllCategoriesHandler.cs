
using Application.Abstractions.Interfaces;
using Application.Common;
using Application.Features.Categories.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Categories.GetAllCategories
{
    public class GetAllCategoriesHandler : IRequestHandler<GetAllCategoriesQuery, ResultOfT<List<CategoryResponse>>>
    {
        private readonly IAppDbContext _context;

        public GetAllCategoriesHandler(IAppDbContext context)
        {
            _context = context;
        }

        public async Task<ResultOfT<List<CategoryResponse>>> Handle(
            GetAllCategoriesQuery request,
            CancellationToken cancellationToken)
        {
            List<CategoryResponse> categories = await _context.Categories
                .AsNoTracking()
                .Select(c => new CategoryResponse
                {
                    Id = c.Id,
                    NameAr = c.NameAr!,
                    NameEn = c.NameEn!,
                    DescriptionAr = c.DescriptionAr,
                    DescriptionEn = c.DescriptionEn,
                    CreatedAt = c.CreatedAt,
                    UpdatedAt = c.UpdatedAt,
                })
                .ToListAsync(cancellationToken);

            return ResultOfT<List<CategoryResponse>>.Succeeded(categories);
        }
    }
}
