using Application.Abstractions.Interfaces;
using Application.Abstractions.Repositories;
using Application.Common;
using Application.Features.Campaigns.DTOs;
using Domain.Entities;
using Domain.Exceptions;
using MediatR;

namespace Application.Features.Campaigns.CreateCampaign
{

    public class CreateCampaignCommandHandler : IRequestHandler<CreateCampaignCommand, ResultOfT<CampaignResponse>>
    {
        private readonly IGenericRepository<Campaign> _campaignRepository;
        private readonly IGenericRepository<Category> _categoryRepository;
        private readonly TimeProvider _timeProvider;
        private readonly IUnitOfWork _unitOfWork;

        public CreateCampaignCommandHandler(IGenericRepository<Campaign> campaignRepository,
         IUnitOfWork unitOfWork, TimeProvider timeProvider,
         IGenericRepository<Category> categoryRepository)
        {
            _campaignRepository = campaignRepository;
            _unitOfWork = unitOfWork;
            _timeProvider = timeProvider;
            _categoryRepository = categoryRepository;
        }
        public async Task<ResultOfT<CampaignResponse>> Handle(CreateCampaignCommand request, CancellationToken cancellationToken)
        {
            Category? category = await _categoryRepository.GetByIdAsync(request.CategoryId, cancellationToken);

            if (category == null)
            {
                return ResultOfT<CampaignResponse>.Failed(
                    new Error(
                        "Category.NotFound",
                        "The specified category was not found.",
                        ErrorType.NotFound));
            }
            DateTime timeNow = _timeProvider.GetUtcNow().UtcDateTime;
            try
            {
                Campaign campaign = Campaign.Create(
                    request.TitleAr,
                    request.TitleEn,
                    request.DescriptionAr,
                    request.DescriptionEn,
                    request.GoalAmount,
                    request.EndDate,
                    request.CategoryId,
                    request.CreatedByUserId,
                    timeNow
                );

                await _campaignRepository.AddAsync(campaign, cancellationToken);
                await _unitOfWork.CompleteAsync(cancellationToken);

                CampaignResponse response = new CampaignResponse
                {
                    TitleAr = campaign.TitleAr,
                    TitleEn = campaign.TitleEn,
                    DescriptionAr = campaign.DescriptionAr,
                    DescriptionEn = campaign.DescriptionEn,
                    CategoryId = campaign.CategoryId,
                    GoalAmount = campaign.GoalAmount,
                    EndDate = campaign.EndDate,
                    RaisedAmount = campaign.RaisedAmount,
                    Status = campaign.Status.ToString(),
                    RowVersion = campaign.RowVersion,
                    Id = campaign.Id
                };

                return ResultOfT<CampaignResponse>.Succeeded(response);
            }
            catch (CampaignInvalidGoalAmountException)
            {
                return ResultOfT<CampaignResponse>.ValidationFailure(
                    new Dictionary<string, string[]>
                    {
                        ["GoalAmount"] = ["Goal amount must be greater than zero."]
                    });
            }
            catch (CampaignEndDateInPastException)
            {
                return ResultOfT<CampaignResponse>.Failed(
                    new Error(
                        "Campaign.EndDateInPast",
                        "Campaign end date must be in the future.",
                        ErrorType.Validation));
            }
        }
        }
}
