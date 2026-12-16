using Application.Features.Auth.Register;
using FluentValidation.TestHelper;

namespace DonationHub.UnitTests.Application
{
    public class RegisterCommandValidatorTests
    {
        private readonly RegisterCommandValidator _validator = new();

        [Fact]
        public void Validate_WhenFullNameIsEmpty_ShouldHaveValidationError()
        {
            // Arrange
            RegisterCommand command = new(
                "",
                "rowida@example.com",
                "Password123",
                "en"
            );

            // Act
            var result = _validator.TestValidate(command);

            // Assert
            result.ShouldHaveValidationErrorFor(x => x.FullName);
        }

        [Fact]
        public void Validate_WhenEmailIsInvalid_ShouldHaveValidationError()
        {
            // Arrange
            RegisterCommand command = new(
                "Rowida Hany",
                "rowida-email",
                "Password123",
                "en"
            );

            // Act
            var result = _validator.TestValidate(command);

            // Assert
            result.ShouldHaveValidationErrorFor(x => x.Email);
        }

        [Fact]
        public void Validate_WhenEmailIsEmpty_ShouldHaveValidationError()
        {
            // Arrange
            RegisterCommand command = new(
                "Rowida Hany",
                "",
                "Password123",
                "en"
            );

            // Act
            var result = _validator.TestValidate(command);

            // Assert
            result.ShouldHaveValidationErrorFor(x => x.Email);
        }

        [Fact]
        public void Validate_WhenPasswordIsEmpty_ShouldHaveValidationError()
        {
            // Arrange
            RegisterCommand command = new(
                "Rowida Hany",
                "rowida@example.com",
                "",
                "en"
            );

            // Act
            var result = _validator.TestValidate(command);

            // Assert
            result.ShouldHaveValidationErrorFor(x => x.Password);
        }

        [Fact]
        public void Validate_WhenPreferredLanguageIsInvalid_ShouldHaveValidationError()
        {
            // Arrange
            RegisterCommand command = new(
                "Rowida Hany",
                "rowida@example.com",
                "Password123",
                "fr"
            );

            // Act
            var result = _validator.TestValidate(command);

            // Assert
            result.ShouldHaveValidationErrorFor(x => x.PreferredLanguage);
        }

        [Theory]
        [InlineData("ar")]
        [InlineData("en")]
        public void Validate_WhenPreferredLanguageIsValid_ShouldNotHaveValidationError(string language)
        {
            // Arrange
            RegisterCommand command = new(
                "Rowida Hany",
                "rowida@example.com",
                "Password123",
                language
            );

            // Act
            var result = _validator.TestValidate(command);

            // Assert
            result.ShouldNotHaveValidationErrorFor(x => x.PreferredLanguage);
        }

        [Fact]
        public void Validate_WhenAllDataIsValid_ShouldNotHaveAnyValidationErrors()
        {
            // Arrange
            RegisterCommand command = new(
                "Rowida Hany",
                "rowida@example.com",
                "Password123",
                "en"
            );

            // Act
            var result = _validator.TestValidate(command);

            // Assert
            result.ShouldNotHaveAnyValidationErrors();
        }
    }
}
