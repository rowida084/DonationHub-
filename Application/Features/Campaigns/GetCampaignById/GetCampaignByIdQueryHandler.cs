using Application.Abstractions.Repositories;
using Application.Common;
using Application.Features.Campaigns.DTOs;
using Domain.Entities;
using MediatR;

namespace Application.Features.Campaigns.GetCampaignById
{
    public class GetCampaignByIdQueryHandler : IRequestHandler<GetCampaignByIdQuery, ResultOfT<GetCampaignByIdResponse>>
    {
        private readonly IGenericRepository<Campaign> _campaignRepository;
        private readonly TimeProvider _timeProvider;
        public GetCampaignByIdQueryHandler(IGenericRepository<Campaign> campaignRepository, TimeProvider timeProvider)
        {
            _campaignRepository = campaignRepository;
            _timeProvider = timeProvider;
        }

        async Task<ResultOfT<GetCampaignByIdResponse>> IRequestHandler<GetCampaignByIdQuery, ResultOfT<GetCampaignByIdResponse>>
            .Handle(GetCampaignByIdQuery request, CancellationToken cancellationToken)
        {
            Campaign? campaign = await _campaignRepository.GetByIdAsync(request.Id, cancellationToken);
            if (campaign == null)
                return ResultOfT<GetCampaignByIdResponse>.Failed
                    (new Error("Campaign.NotFound", "Campaign not found.", ErrorType.NotFound));

            bool isArabic = string.Equals(request.language, "ar", StringComparison.OrdinalIgnoreCase);
            string title = isArabic ? campaign.TitleAr : campaign.TitleEn;
            string description = isArabic ? campaign.DescriptionAr : campaign.DescriptionEn;
            decimal progressPercent = Math.Min(100m, campaign.RaisedAmount / campaign.GoalAmount * 100m);
            DateTime now = _timeProvider.GetUtcNow().UtcDateTime;
            int daysLeft = Math.Max(0, (int)Math.Ceiling((campaign.EndDate - now).TotalDays));

            GetCampaignByIdResponse response = new GetCampaignByIdResponse
            {
                Id = campaign.Id,
                Title = title,
                Description = description,
                Status = campaign.Status.ToString(),
                CategoryId = campaign.CategoryId,
                EndDate = campaign.EndDate,
                UpdatedAt = campaign.UpdatedAt,
                CreatedAt = campaign.CreatedAt,
                GoalAmount = campaign.GoalAmount,
                RaisedAmount = campaign.RaisedAmount,
                DaysLeft = daysLeft,
                ProgressPercent = progressPercent,
                BannerFileName = campaign.BannerFileName,
            };
            return ResultOfT<GetCampaignByIdResponse>.Succeeded(response);
        }
    }
}
