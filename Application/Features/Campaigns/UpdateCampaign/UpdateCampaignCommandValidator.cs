using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Campaigns.UpdateCampaign
{
    public class UpdateCampaignCommandValidator : AbstractValidator<UpdateCampaignCommand>
    {
        public UpdateCampaignCommandValidator() 
        {
            RuleFor(x => x.TitleAr).NotEmpty().MaximumLength(100);
            RuleFor(x=>x.TitleEn).NotEmpty().MaximumLength(100);
            RuleFor(x => x.DescriptionAr).NotEmpty();
            RuleFor(x => x.DescriptionEn).NotEmpty();
            RuleFor(x => x.CategoryId).NotEmpty();
            RuleFor(x=>x.RowVersion).NotEmpty();
            RuleFor(x => x.GoalAmount).GreaterThan(0);
        }
    }
}
