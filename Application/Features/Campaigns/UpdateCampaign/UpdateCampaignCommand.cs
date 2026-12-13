using Application.Common;
using Application.Features.Campaigns.DTOs;
using MediatR;

namespace Application.Features.Campaigns.UpdateCampaign
{
    public record UpdateCampaignCommand(
     Guid Id,
     string TitleAr,
     string TitleEn,
     string DescriptionAr,
     string DescriptionEn,
     decimal GoalAmount,
     DateTime EndDate,
     Guid CategoryId,
     byte[] RowVersion) : IRequest<ResultOfT<CampaignResponse>>;

}
