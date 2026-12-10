
using Application.Abstractions.Interfaces;
using Application.Abstractions.Repositories;
using Application.Common;
using Domain.Entities;
using MediatR;

namespace Application.Features.Categories.DeleteCategory
{
    public class DeleteCategoryHandler : IRequestHandler<DeleteCategoryCommand, ResultOfT<bool>>
    {
        private readonly IGenericRepository<Category> _categoryRepository;
        private readonly IGenericRepository<Campaign> _campaignRepository;
        private readonly TimeProvider _timeProvider;
        private readonly IUnitOfWork _unitOfWork;

        public DeleteCategoryHandler(
            IGenericRepository<Category> categoryRepository,
            TimeProvider timeProvider,
            IUnitOfWork unitOfWork,
            IGenericRepository<Campaign> campaignRepository)
        {
            _categoryRepository = categoryRepository;
            _timeProvider = timeProvider;
            _unitOfWork = unitOfWork;
            _campaignRepository = campaignRepository;
        }

        public async Task<ResultOfT<bool>> Handle(
            DeleteCategoryCommand request,
            CancellationToken cancellationToken)
        {
            Category? category = await _categoryRepository.GetByIdAsync(request.Id, cancellationToken);

            if (category == null)
                return ResultOfT<bool>.Failed(new Error("Category.NotFound","The requested category was not found.",
                   ErrorType.NotFound));

            bool hasCampaign = await _campaignRepository.AnyAsync(
                c => c.CategoryId == request.Id && !c.IsDeleted, cancellationToken);

            if (hasCampaign)
            {
                return ResultOfT<bool>.Failed(new Error(
                    "Category.HasCampaigns",
                    "Cannot delete a category that has associated campaigns.",
                    ErrorType.Conflict
                ));
            }

            category.Delete(hasCampaign, _timeProvider.GetUtcNow().UtcDateTime);

            await _unitOfWork.CompleteAsync(cancellationToken);

            return ResultOfT<bool>.Succeeded(true);
        }
    }
}
