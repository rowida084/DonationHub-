namespace Domain.Exceptions
{
    public class CampaignEndDateInPastException : Exception
    {
        public CampaignEndDateInPastException()
                   : base("Campaign end date must be in the future.")
        {
        }
    }
}
