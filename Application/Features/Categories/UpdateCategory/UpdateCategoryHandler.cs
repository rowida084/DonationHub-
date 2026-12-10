using Application.Abstractions.Interfaces;
using Application.Abstractions.Repositories;
using Application.Common;
using Application.Features.Categories.DTOs;
using Domain.Entities;
using MediatR;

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
            Category? category = await _categoryRepository.GetByIdAsync(request.Id, cancellationToken);
            if (category == null)
            {
                return ResultOfT<CategoryResponse>.Failed(new Error("Category.NotFound", "The requested category was not found.", ErrorType.NotFound));
            }
            bool isDuplicate = await _categoryRepository.AnyAsync
                (x => !x.IsDeleted && x.Id != request.Id &&
                (x.NameAr == request.NameAr || x.NameEn == request.NameEn), cancellationToken, ignoreQueryFilters: true);

            if (isDuplicate)
            {
                return ResultOfT<CategoryResponse>.Failed(new Error("Category.DuplicateName","Category name already exists.",
                    ErrorType.Conflict));
            }

            category!.Update(request.NameAr, request.NameEn, request.DescriptionAr, request.DescriptionEn,
                _timeProvider.GetUtcNow().UtcDateTime);
            await _unitOfWork.CompleteAsync(cancellationToken);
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
