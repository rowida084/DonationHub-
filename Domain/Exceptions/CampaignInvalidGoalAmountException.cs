using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Exceptions
{
    public class CampaignInvalidGoalAmountException : Exception
    {
        public CampaignInvalidGoalAmountException()
            : base("Campaign goal amount must be greater than zero.")
        {
        }
    }
}
