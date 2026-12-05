using Application.Common;
using Application.Features.Categories.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Abstractions.Services
{
    public interface ICategoryService
    {
        Task<ResultOfT<CategoryResponse>> CreateCategoryAsync(CreateCategoryRequest request);
        Task<List<CategoryResponse>> GetAllCategoriesAsync();
        Task<ResultOfT<CategoryResponse>> GetCategoryByIdAsync(Guid id);
        Task<ResultOfT<CategoryResponse>> UpdateCategoryAsync(Guid id,UpdateCategoryRequest request);
        Task<Result> DeleteCategoryAsync(Guid id);
    }
}
