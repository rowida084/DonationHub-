using Application.Abstractions.Interfaces;
using Application.Common;
using Application.Features.Categories.DTOs;
using Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Categories.GetCategoryById
{
    public class GetCategoryByIdHandler : IRequestHandler<GetCategoryByIdQuery, ResultOfT<CategoryResponse>>
    {
        private readonly IAppDbContext _context;
        public GetCategoryByIdHandler(IAppDbContext context)
        {
            _context = context;
        }
        public async Task<ResultOfT<CategoryResponse>> Handle(GetCategoryByIdQuery request, CancellationToken cancellationToken)
        {
            CategoryResponse? response = await _context.Categories.AsNoTracking().Where(x =>
               x.Id == request.id).Select(x => new CategoryResponse
               {
                   Id = x.Id,
                   NameAr = x.NameAr!,
                   NameEn = x.NameEn!,
                   DescriptionAr = x.DescriptionAr,
                   DescriptionEn = x.DescriptionEn,
                   CreatedAt = x.CreatedAt,
                   UpdatedAt = x.UpdatedAt
               }).FirstOrDefaultAsync(cancellationToken);
            if (response == null)
            {
                return ResultOfT<CategoryResponse>.Failed(new Error("Category.NotFound","The requested category was not found.",
                 ErrorType.NotFound));
            }
            return ResultOfT<CategoryResponse>.Succeeded(response);
        }
    }
}
