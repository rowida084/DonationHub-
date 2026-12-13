using Application.Common;
using Application.Features.Campaigns.DTOs;
using MediatR;

namespace Application.Features.Campaigns.GetCampaignById
{
    public record GetCampaignByIdQuery(Guid Id,string language) :
        IRequest<ResultOfT< GetCampaignByIdResponse>>;

}
