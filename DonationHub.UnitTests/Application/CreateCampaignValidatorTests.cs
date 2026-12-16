using Application.Features.Campaigns.CreateCampaign;
using FluentValidation.TestHelper;

namespace DonationHub.UnitTests.Application
{
    public class CreateCampaignValidatorTests
    {
        private readonly CreateCampaignCommandValidator _validator = new();

        [Theory]
        [InlineData("", "Education Campaign", "TitleAr")]
        [InlineData("حملة تعليم", "", "TitleEn")]
        public void Validate_WhenTitleIsEmpty_ShouldHaveValidationError(string titleAr, string titleEn, string propertyName)
        {
            // Arrange
            CreateCampaignCommand command = new(
     titleAr,
     titleEn,
     "وصف الحملة",
     "Campaign Description",
     1000,
     DateTime.Now.AddMonths(1),
     Guid.NewGuid(),
     Guid.NewGuid()
 );

            // Act
            var result = _validator.TestValidate(command);

            // Assert
            if (propertyName == "TitleAr")
                result.ShouldHaveValidationErrorFor(x => x.TitleAr);
            else
                result.ShouldHaveValidationErrorFor(x => x.TitleEn);
        }

        [Theory]
        [InlineData("TitleAr")]
        [InlineData("TitleEn")]
        public void Validate_WhenTitleExceeds100Characters_ShouldHaveValidationError(string propertyName)
        {
            // Arrange
            string longTitle = new string('A', 101);

            CreateCampaignCommand command = new(
                propertyName == "TitleAr" ? longTitle : "حملة تعليم",
                propertyName == "TitleEn" ? longTitle : "Education Campaign",
                "وصف الحملة",
                "Campaign Description",
                1000,
                DateTime.Now.AddMonths(1),
                Guid.NewGuid(),
                Guid.NewGuid()
            );

            // Act
            var result = _validator.TestValidate(command);

            // Assert
            if (propertyName == "TitleAr")
                result.ShouldHaveValidationErrorFor(x => x.TitleAr);
            else
                result.ShouldHaveValidationErrorFor(x => x.TitleEn);
        }

        [Theory]
        [InlineData("DescriptionAr")]
        [InlineData("DescriptionEn")]
        public void Validate_WhenDescriptionIsEmpty_ShouldHaveValidationError(string propertyName)
        {
            // Arrange
            CreateCampaignCommand command = new(
                "حملة تعليم",
                "Education Campaign",
                propertyName == "DescriptionAr" ? "" : "وصف الحملة",
                propertyName == "DescriptionEn" ? "" : "Campaign Description",
                1000,
                DateTime.Now.AddMonths(1),
                Guid.NewGuid(),
                Guid.NewGuid()
            );

            // Act
            var result = _validator.TestValidate(command);

            // Assert
            if (propertyName == "DescriptionAr")
                result.ShouldHaveValidationErrorFor(x => x.DescriptionAr);
            else
                result.ShouldHaveValidationErrorFor(x => x.DescriptionEn);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-100)]
        public void Validate_WhenGoalAmountIsNotGreaterThanZero_ShouldHaveValidationError(decimal goalAmount)
        {
            // Arrange
            CreateCampaignCommand command = new(
                "حملة تعليم",
                "Education Campaign",
                "وصف الحملة",
                "Campaign Description",
                goalAmount,
                DateTime.Now.AddMonths(1),
                Guid.NewGuid(),
                Guid.NewGuid()
            );

            // Act
            var result = _validator.TestValidate(command);

            // Assert
            result.ShouldHaveValidationErrorFor(x => x.GoalAmount);
        }

        [Fact]
        public void Validate_WhenCategoryIdIsEmpty_ShouldHaveValidationError()
        {
            // Arrange
            CreateCampaignCommand command = new(
                "حملة تعليم",
                "Education Campaign",
                "وصف الحملة",
                "Campaign Description",
                1000,
                DateTime.Now.AddMonths(1),
                Guid.Empty,
                Guid.NewGuid()
            );

            // Act
            var result = _validator.TestValidate(command);

            // Assert
            result.ShouldHaveValidationErrorFor(x => x.CategoryId);
        }
        [Fact]
        public void Validate_WhenAllDataIsValid_ShouldNotHaveValidationErrors()
        {
            // Arrange
            CreateCampaignCommand command = new(
                "حملة تعليم",
                "Education Campaign",
                "وصف الحملة",
                "Campaign Description",
                1000,
                DateTime.Now.AddMonths(1),
                Guid.NewGuid(),
                Guid.NewGuid()
            );

            // Act
            var result = _validator.TestValidate(command);

            // Assert
            result.ShouldNotHaveAnyValidationErrors();
        }
    }
}
