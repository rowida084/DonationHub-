using Application.Abstractions.Interfaces;
using Application.Abstractions.Repositories;
using Application.Abstractions.Services;
using Application.Common;
using Application.Features.Categories.DTOs;
using Domain.Entities;
using Infrastructure.Repositories;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text;

namespace Infrastructure.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly IGenericRepository<Category> _categoryRepository;
        private readonly IGenericRepository<Campaign> _campaignRepository;
        private readonly TimeProvider _timeProvider;
        private readonly ILogger<CategoryService> _logger;
        private readonly IUnitOfWork _unitOfWork;
        public CategoryService(IGenericRepository<Category> categoryRepository, TimeProvider timeProvider,
            ILogger<CategoryService> logger, IUnitOfWork unitOfWork,
            IGenericRepository<Campaign> campaignRepository)
        {
            _categoryRepository = categoryRepository;
            _timeProvider = timeProvider;
            _logger = logger;
            _unitOfWork = unitOfWork;
            _campaignRepository = campaignRepository;
        }

        public async Task<ResultOfT<CategoryResponse>> CreateCategoryAsync
            (CreateCategoryRequest request, CancellationToken ct)
        {
            Category newCategory;
          
            try
            {
                 newCategory = Category.Create(request.NameAr, request.NameEn, request.DescriptionAr!,
                    request.DescriptionEn!, _timeProvider.GetUtcNow().UtcDateTime);
            }
            catch(ArgumentException ex)
            {
                _logger.LogWarning(ex, "Invalid category data");
                return ResultOfT<CategoryResponse>.Failed(new Error("Category.InvalidData","The category data is invalid.",
                ErrorType.Validation));
            }

            Category? alredyExist = await _categoryRepository.GetFirstOrDefaultAsync(x => x.NameAr == request.NameAr,ct);
            if (alredyExist != null)
            {
                _logger.LogWarning("Category creation rejected: Arabic name '{NameAr}' already exists."
                    ,request.NameAr);
                return ResultOfT<CategoryResponse>.Failed(new Error("Category.DuplicateName","Category name already exists.",
                 ErrorType.Conflict));
            }
            alredyExist = await _categoryRepository.GetFirstOrDefaultAsync(x => x.NameEn == request.NameEn,ct);
            if (alredyExist != null)
            {
                _logger.LogWarning("Category creation rejected: English name '{NameEn}' already exists.",
                         request.NameEn);
                return ResultOfT<CategoryResponse>.Failed(new Error("Category.DuplicateName","Category name already exists.",
                 ErrorType.Conflict));
            }

            await _categoryRepository.AddAsync(newCategory,ct);

            try
            {
                await _unitOfWork.CompleteAsync();
            }
            catch (DbUpdateException ex)
            {
                if(ex.InnerException is SqlException sqlEx)
                {
                    if (sqlEx.Number == 2601 || sqlEx.Number == 2627) 
                    {
                        _logger.LogWarning(ex, "Category creation failed because the name already exists.");
                        return ResultOfT<CategoryResponse>.Failed(new Error("Category.DuplicateName", "Category name already exists.",
                   ErrorType.Conflict));
                    }
                }
                _logger.LogError(ex, "Failed to save category");
                return ResultOfT<CategoryResponse>.Failed(new Error("Category.SaveFailed","An unexpected error occurred while saving the category.",
                ErrorType.Failure));
            }
            CategoryResponse response = new CategoryResponse
            {
                Id=newCategory.Id,
                NameAr = newCategory.NameAr!,
                NameEn = newCategory.NameEn!,
                DescriptionAr = newCategory.DescriptionAr,
                DescriptionEn = newCategory.DescriptionEn,
                CreatedAt = newCategory.CreatedAt,
            };
      
            return ResultOfT<CategoryResponse>.Succeeded(response);

        }

        public async Task<Result> DeleteCategoryAsync(Guid id,CancellationToken ct)
        {
            Category? deletedCategory =await _categoryRepository.GetByIdAsync(id, ct);
            if(deletedCategory==null)
            {
                _logger.LogWarning("Category with ID {CategoryId} was not found.", id);
                return Result.Failed(new Error("Category.NotFound","The requested category was not found.",
                  ErrorType.NotFound));
            }
            bool hasCampaign = await _campaignRepository.AnyAsync(x=>x.CategoryId == id,ct,true);
            if (hasCampaign)
            {
                _logger.LogWarning("Category with ID {CategoryId} cannot be deleted because it has campaigns.",id);
                return Result.Failed(new Error("Category.HasCampaigns","Cannot delete a category that has associated campaigns.",
          ErrorType.Conflict));
            }
            deletedCategory.Delete(hasCampaign,_timeProvider.GetUtcNow().UtcDateTime);
            try
            {
                await _unitOfWork.CompleteAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to delete category with ID {CategoryId}.", id);
                return Result.Failed(new Error("Category.SaveFailed", "An unexpected error occurred while saving the category.",
            ErrorType.Failure));
            }
            return Result.Succeeded();
        }

        public async Task<List<CategoryResponse>> GetAllCategoriesAsync(CancellationToken ct)
        {
            List<Category> categories = await _categoryRepository.GetAllAsync(ct);
            List<CategoryResponse> responses =
                categories.Select(x => new CategoryResponse
                {
                    Id = x.Id,
                    NameAr = x.NameAr!,
                    NameEn = x.NameEn!,
                    DescriptionAr = x.DescriptionAr,
                    DescriptionEn = x.DescriptionEn,
                    CreatedAt = x.CreatedAt
                }).ToList();
            return responses;
        }

        public async Task<ResultOfT<CategoryResponse>> GetCategoryByIdAsync(Guid id,CancellationToken ct)
        {
            Category? category= await _categoryRepository.GetByIdAsync(id,ct);
            if(category == null)
            {
                _logger.LogWarning("Category with ID {CategoryId} was not found.", id);
                return ResultOfT<CategoryResponse>.Failed(new Error("Category.NotFound","The requested category was not found.",
       ErrorType.NotFound));
            }
            CategoryResponse response = new CategoryResponse
            {
                Id = category.Id,
                NameAr = category.NameAr!,
                NameEn = category.NameEn!,
                DescriptionAr = category.DescriptionAr!,
                DescriptionEn = category.DescriptionEn!,
                CreatedAt = category.CreatedAt
            };
            return ResultOfT<CategoryResponse>.Succeeded(response);
        }

        public async Task<ResultOfT<CategoryResponse>> UpdateCategoryAsync
            (Guid id, UpdateCategoryRequest request,CancellationToken ct)
        {
            Category? updatedCategory = await _categoryRepository.GetByIdAsync(id, ct);
            if (updatedCategory == null)
            {
                _logger.LogWarning("Category with ID {CategoryId} was not found.", id);
                return ResultOfT<CategoryResponse>.Failed(new Error(
                    "Category.NotFound",
                    "The requested category was not found.",
                    ErrorType.NotFound
                ));
            }

            Category? existingCategory = await _categoryRepository.GetFirstOrDefaultAsync(
                  x => x.NameEn == request.NameEn && x.Id != id, ct);
            if (existingCategory != null)
            {
                _logger.LogWarning("Category update rejected: English name '{NameEn}' already exists.",
                                     request.NameEn);
                return ResultOfT<CategoryResponse>.Failed(new Error("Category.DuplicateName", "Category name already exists.",
              ErrorType.Conflict));
            }

            existingCategory = await _categoryRepository.GetFirstOrDefaultAsync(
                 x => x.NameAr == request.NameAr && x.Id != id, ct);
            if (existingCategory != null)
            {
                _logger.LogWarning("Category update rejected: Arabic name '{NameAr}' already exists.",
                                     request.NameAr);
                return ResultOfT<CategoryResponse>.Failed(new Error("Category.DuplicateName", "Category name already exists.",
               ErrorType.Conflict));
            }

            try
            {
            updatedCategory.Update(request.NameAr,request.NameEn,request.DescriptionAr
                ,request.DescriptionEn,_timeProvider.GetUtcNow().UtcDateTime);
         
            }
            catch(ArgumentException ex)
            {
                _logger.LogWarning(ex, "Invalid category update data.");
                return ResultOfT<CategoryResponse>.Failed(new Error("Category.InvalidData","The category data is invalid.",
                ErrorType.Validation));
            }
            _categoryRepository.Update(updatedCategory);
            try
            {
                await _unitOfWork.CompleteAsync();
            }
            catch (DbUpdateException ex)
            {
                if (ex.InnerException is SqlException sqlEx)
                {
                    if (sqlEx.Number == 2601 || sqlEx.Number == 2627)
                    {
                        _logger.LogWarning(ex, "Category update failed because the name already exists.");
                        return ResultOfT<CategoryResponse>.Failed(new Error( "Category.DuplicateName","Category name already exists.",
             ErrorType.Conflict));
                    }
                }
                _logger.LogError(ex, "Failed to update category.");
                return ResultOfT<CategoryResponse>.Failed(new Error("Category.DuplicateName", "Category name already exists.",
                 ErrorType.Conflict));
            }
            CategoryResponse response = new CategoryResponse
            {
                Id = updatedCategory.Id,
                NameAr = updatedCategory.NameAr!,
                NameEn = updatedCategory.NameEn!,
                DescriptionAr = updatedCategory.DescriptionAr!,
                DescriptionEn = updatedCategory.DescriptionEn!,
                CreatedAt = updatedCategory.CreatedAt,
                UpdatedAt = updatedCategory.UpdatedAt
            };
            return ResultOfT<CategoryResponse>.Succeeded(response);
        }
    }
}
