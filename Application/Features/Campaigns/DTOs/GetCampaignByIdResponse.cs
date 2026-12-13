using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Campaigns.DTOs
{
    public class GetCampaignByIdResponse
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal GoalAmount { get; set; }
        public decimal RaisedAmount { get; set; }
        public DateTime EndDate { get; set; }
        public Guid CategoryId { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public decimal ProgressPercent { get; set; }
        public string? BannerFileName { get; private set; }
        public int DaysLeft { get; set; }
    }
}
