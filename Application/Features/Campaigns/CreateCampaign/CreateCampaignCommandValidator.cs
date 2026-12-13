using Domain.Entities;
using FluentValidation;

namespace Application.Features.Campaigns.CreateCampaign
{
    public class CreateCampaignCommandValidator:AbstractValidator<CreateCampaignCommand>
    {
        public CreateCampaignCommandValidator() 
        {
            RuleFor(x => x.TitleAr).MaximumLength(100).NotEmpty();
            RuleFor(x => x.TitleEn).MaximumLength(100).NotEmpty();
            RuleFor(x => x.DescriptionAr).NotEmpty();
            RuleFor(x => x.DescriptionEn).NotEmpty();
            RuleFor(x => x.GoalAmount ).GreaterThan(0);
            RuleFor(x => x.CategoryId).NotEmpty();
            
        }
    }
}
