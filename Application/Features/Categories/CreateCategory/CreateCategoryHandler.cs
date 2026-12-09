using Application.Abstractions.Interfaces;
using Application.Abstractions.Repositories;
using Application.Common;
using Application.Features.Categories.DTOs;
using Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Categories.CreateCategory
{
    public class CreateCategoryHandler : IRequestHandler<CreateCategoryCommand, ResultOfT<CategoryResponse>>
    { 
        private readonly IGenericRepository<Category> _categoryRepository;
        private readonly TimeProvider _timeProvider;
        private readonly IUnitOfWork _unitOfWork;
        public CreateCategoryHandler(IGenericRepository<Category> categoryRepository,
            IUnitOfWork unitOfWork,TimeProvider timeProvider)
        {
            _categoryRepository = categoryRepository;
            _unitOfWork = unitOfWork;
            _timeProvider = timeProvider;
        }
        public async Task<ResultOfT<CategoryResponse>> Handle(CreateCategoryCommand request, CancellationToken cancellationToken)
        {
            bool isExist = await _categoryRepository.AnyAsync(c => c.NameAr == request.NameAr
               || c.NameEn == request.NameEn);
            if (isExist)
                return ResultOfT<CategoryResponse>.Failed("Category.DuplicateName");
            Category newCategory =  Category.Create
            (
              request.NameAr,
              request.NameEn,
              request.DescriptionAr!,
              request.DescriptionEn!,
              _timeProvider.GetUtcNow().UtcDateTime
            );
            await _categoryRepository.AddAsync( newCategory );

             await _unitOfWork.CompleteAsync();
          
            CategoryResponse response = new CategoryResponse
            {
                Id=newCategory.Id,
                NameAr = newCategory.NameAr!,
                DescriptionAr = newCategory.DescriptionAr,
                NameEn = newCategory.NameEn!,
                DescriptionEn = newCategory.DescriptionEn,
                CreatedAt = newCategory.CreatedAt,
                UpdatedAt = newCategory.UpdatedAt
            };
                
            return ResultOfT<CategoryResponse>.Succeeded( response );
        }
    }
}
