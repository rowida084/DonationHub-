using Application.Abstractions.Interfaces;
using Application.Abstractions.Repositories;
using Application.Common;
using Application.Features.Categories.DTOs;
using Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Categories.UpdateCategory
{
    public class UpdateCategoryHandler : IRequestHandler<UpdateCategoryCommand, ResultOfT<CategoryResponse>>
    {
        private readonly IGenericRepository<Category> _categoryRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly TimeProvider _timeProvider;
        public UpdateCategoryHandler(IGenericRepository<Category> categoryRepository, IUnitOfWork unitOfWork, TimeProvider timeProvider)
        {
            _categoryRepository = categoryRepository;
            _unitOfWork = unitOfWork;
            _timeProvider = timeProvider;
        }

        public async Task<ResultOfT<CategoryResponse>> Handle(UpdateCategoryCommand request, CancellationToken cancellationToken)
        {
            Category? category = await _categoryRepository.GetByIdAsync(request.Id);
            if (category == null)
            {
               return ResultOfT<CategoryResponse>.Failed("Category.NotFound");
            }
            bool isDuplicate = await _categoryRepository.AnyAsync
                (x => !x.IsDeleted &&x.Id != request.Id &&
                (x.NameAr == request.NameAr || x.NameEn == request.NameEn),ignoreQueryFilters: true);

            if (isDuplicate)
            {
                return ResultOfT<CategoryResponse>.Failed("Category.DuplicateName");
            }

            category!.Update(request.NameAr, request.NameEn, request.DescriptionAr, request.DescriptionEn,
                _timeProvider.GetUtcNow().UtcDateTime);
            await _unitOfWork.CompleteAsync();
            CategoryResponse response = new CategoryResponse
            {
                Id = category.Id,
                NameAr = category.NameAr!,
                NameEn = category.NameEn!,
                DescriptionEn = category.DescriptionEn,
                DescriptionAr = category.DescriptionAr,
                UpdatedAt = category.UpdatedAt,
                CreatedAt = category.CreatedAt
            };
            return ResultOfT<CategoryResponse>.Succeeded(response);
        }
    }
}
