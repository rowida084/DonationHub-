namespace Domain.Exceptions
{
    public class CampaignExpiredException : Exception
    {
        public CampaignExpiredException()
            : base("Campaign has expired.")
        {
        }
    }
}
