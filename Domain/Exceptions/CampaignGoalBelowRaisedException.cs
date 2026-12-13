namespace Domain.Exceptions
{
    public class CampaignGoalBelowRaisedException : Exception
    {
        public CampaignGoalBelowRaisedException()
            : base("Campaign goal amount cannot be less than the raised amount.")
        {
        }
    }
}
