using Application.Abstractions.Interfaces;
using Application.Common;
using Application.Features.Campaigns.DTOs;
using Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Campaigns.GetCampaigns
{
    public class GetCampaignsQueryHandler : IRequestHandler<GetCampaignsQuery, ResultOfT<List<GetCampaignsResponse>>>
    {
        private readonly IAppDbContext _context;
        private readonly TimeProvider _timeProvider;
        public GetCampaignsQueryHandler(IAppDbContext context, TimeProvider timeProvider)
        {
            _context = context;
            _timeProvider = timeProvider;
        }

        public async Task<ResultOfT<List<GetCampaignsResponse>>> Handle(GetCampaignsQuery request, CancellationToken cancellationToken)
        {
            DateTime now = _timeProvider.GetUtcNow().UtcDateTime;
            List<Campaign> campaigns =await _context.Campaigns.AsNoTracking()
        .Where(c => c.Status == CampaignStatus.Active)
        .ToListAsync(cancellationToken);

            string language = request.Language.Equals("ar", StringComparison.OrdinalIgnoreCase)
                ? "ar" : "en";

            List<GetCampaignsResponse> response = campaigns.Select(c => new GetCampaignsResponse
            {
                Id = c.Id,
                Title = language == "ar" ? c.TitleAr : c.TitleEn,
                Description = language == "ar" ? c.DescriptionAr : c.DescriptionEn,
                GoalAmount = c.GoalAmount,
                RaisedAmount = c.RaisedAmount,
                EndDate = c.EndDate,
                CategoryId = c.CategoryId,
                Status = c.Status.ToString(),
                ProgressPercent = Math.Min(100m, c.RaisedAmount / c.GoalAmount * 100m),
                DaysLeft = Math.Max(0, (int)Math.Ceiling((c.EndDate - now).TotalDays))
            }).ToList();

            return ResultOfT<List<GetCampaignsResponse>>.Succeeded(response);
        }
    }
}
