using Application.Common;
using Application.Features.Categories.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Abstractions.Services
{
    public interface ICategoryService
    {
        Task<ResultOfT<CategoryResponse>> CreateCategoryAsync(CreateCategoryRequest request,CancellationToken ct);
        Task<List<CategoryResponse>> GetAllCategoriesAsync(CancellationToken ct);
        Task<ResultOfT<CategoryResponse>> GetCategoryByIdAsync(Guid id, CancellationToken ct);
        Task<ResultOfT<CategoryResponse>> UpdateCategoryAsync(Guid id,UpdateCategoryRequest request, CancellationToken ct);
        Task<Result> DeleteCategoryAsync(Guid id, CancellationToken ct);
    }
}
