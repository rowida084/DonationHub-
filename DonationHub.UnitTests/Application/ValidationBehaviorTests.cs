using Application.Common;
using Application.Common.Behaviors;
using FluentAssertions;
using FluentValidation;
using FluentValidation.Results;
using MediatR;
using Moq;

namespace DonationHub.UnitTests.Application
{
    public class ValidationBehaviorTests
    {   
        public class TestRequest : IRequest<Result>
        {
        }

        [Fact]
        public async Task Handle_WhenValidationFails_ShouldReturnValidationFailureAndNotCallNext()
        {
            // Arrange
            var validator = new Mock<IValidator<TestRequest>>();

            validator
             .Setup(x => x.ValidateAsync(
    It.IsAny<TestRequest>(),
    It.IsAny<CancellationToken>()))
                .ReturnsAsync(new ValidationResult(
                    new List<ValidationFailure>
                    {
                new("Name", "Name is required.")
                    }));

            var behavior = new ValidationBehavior<TestRequest, Result>(
                new[] { validator.Object }
            );

            var request = new TestRequest();

            bool nextCalled = false;

            RequestHandlerDelegate<Result> next = (ct) =>
            {
                nextCalled = true;
                return Task.FromResult(Result.Succeeded());
            };

            // Act
            var result = await behavior.Handle(request, next, CancellationToken.None);

            // Assert
            result.Success.Should().BeFalse();
            result.Error!.Code.Should().Be("Validation.Failed");
            nextCalled.Should().BeFalse();
        }

     

        [Fact]
        public async Task Handle_WhenValidationSucceeds_ShouldCallNext()
        {
            // Arrange
            var validator = new Mock<IValidator<TestRequest>>();

            validator
                .Setup(x => x.ValidateAsync(
                    It.IsAny<TestRequest>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(new ValidationResult());

            var behavior = new ValidationBehavior<TestRequest, Result>(
                new[] { validator.Object }
            );

            var request = new TestRequest();

            bool nextCalled = false;

            RequestHandlerDelegate<Result> next = (ct) =>
            {
                nextCalled = true;
                return Task.FromResult(Result.Succeeded());
            };

            // Act
            var result = await behavior.Handle(request, next, CancellationToken.None);

            // Assert
            result.Success.Should().BeTrue();
            nextCalled.Should().BeTrue();
        }
    }
}
