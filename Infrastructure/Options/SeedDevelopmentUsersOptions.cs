using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Infrastructure.Options
{
    public  class SeedDevelopmentUsersOptions
    {
        public const string SectionName = "SeedDevelopmentUsers";
        [Required]
        [ValidateObjectMembers]
        public SeedUserOptions? CampaignManager {  get; set; }
        [Required]
        [ValidateObjectMembers]
        public SeedUserOptions? Donor {  get; set; }

    }
}
