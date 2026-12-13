using Application.Common;
using MediatR;

namespace Application.Features.Campaigns.DeleteCampaign
{
    public record DeleteCampaignCommand(Guid Id) : IRequest<Result>;

}
