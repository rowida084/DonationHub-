namespace Domain.Exceptions
{
    public class CampaignNotActiveException : Exception
    {
        public CampaignNotActiveException()
             : base("Campaign is not active.")
        {
        }
    }
}
