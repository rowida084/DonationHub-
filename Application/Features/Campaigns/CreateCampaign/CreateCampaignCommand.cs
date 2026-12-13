using Application.Common;
using Application.Features.Campaigns.DTOs;
using MediatR;

namespace Application.Features.Campaigns.CreateCampaign
{
    public record CreateCampaignCommand(string TitleAr, string TitleEn,
        string DescriptionAr, string DescriptionEn, decimal GoalAmount,
        DateTime EndDate, Guid CategoryId,Guid CreatedByUserId) : IRequest<ResultOfT<CampaignResponse>>;

}
