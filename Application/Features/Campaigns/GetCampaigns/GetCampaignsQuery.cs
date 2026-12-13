using Application.Common;
using Application.Features.Campaigns.DTOs;
using MediatR;

namespace Application.Features.Campaigns.GetCampaigns
{
    public record GetCampaignsQuery(string Language)
    : IRequest<ResultOfT<List<GetCampaignsResponse>>>;
}
