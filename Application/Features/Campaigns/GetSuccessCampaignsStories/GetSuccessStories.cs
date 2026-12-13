using Application.Common;
using Application.Features.Campaigns.DTOs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Campaigns.GetSuccessCampaignsStories
{
    public record GetSuccessStoriesQuery(string Language)
       : IRequest<ResultOfT<List<GetCampaignsResponse>>>;
}
