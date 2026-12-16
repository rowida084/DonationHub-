using Application.Abstractions.Interfaces;
using Application.Abstractions.Repositories;
using Application.Features.Campaigns.CreateCampaign;
using Domain.Entities;
using FluentAssertions;
using Moq;
namespace DonationHub.UnitTests.Application
{
    public class CreateCampaignCommandHandlerTests
    {
        [Fact]
        public async Task Handle_WhenCategoryDoesNotExist_ShouldReturnNotFoundAndNotSave()
        {
            // Arrange
            var campaignRepository = new Mock<IGenericRepository<Campaign>>();
            var categoryRepository = new Mock<IGenericRepository<Category>>();
            var unitOfWork = new Mock<IUnitOfWork>();
            var timeProvider = new Mock<TimeProvider>();

            Guid categoryId = Guid.NewGuid();

            categoryRepository
                .Setup(x => x.GetByIdAsync(categoryId, It.IsAny<CancellationToken>()))
                .ReturnsAsync((Category?)null);

            var handler = new CreateCampaignCommandHandler(
                campaignRepository.Object,
                unitOfWork.Object,
                timeProvider.Object,
                categoryRepository.Object
            );

            CreateCampaignCommand command = new(
                "حملة تعليم",
                "Education Campaign",
                "وصف الحملة",
                "Campaign Description",
                1000,
                DateTime.UtcNow.AddMonths(1),
                categoryId,
                Guid.NewGuid()
            );

            // Act
            var result = await handler.Handle(command, CancellationToken.None);

            // Assert
            result.Success.Should().BeFalse();
            result.Error!.Code.Should().Be("Category.NotFound");

            campaignRepository.Verify(
                x => x.AddAsync(It.IsAny<Campaign>(), It.IsAny<CancellationToken>()),
                Times.Never
            );

            unitOfWork.Verify(
                x => x.CompleteAsync(It.IsAny<CancellationToken>()),
                Times.Never
            );
        }

        [Fact]
        public async Task Handle_WhenDataIsValid_ShouldCreateCampaignAndSave()
        {
            // Arrange
            var campaignRepository = new Mock<IGenericRepository<Campaign>>();
            var categoryRepository = new Mock<IGenericRepository<Category>>();
            var unitOfWork = new Mock<IUnitOfWork>();
            var timeProvider = new Mock<TimeProvider>();

            Guid categoryId = Guid.NewGuid();

            Category category = Category.Create(
                "تعليم",
                "Education",
                "وصف",
                "Description",
                DateTime.UtcNow
            );

            categoryRepository
                .Setup(x => x.GetByIdAsync(categoryId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(category);

            timeProvider
                .Setup(x => x.GetUtcNow())
                .Returns(DateTimeOffset.UtcNow);

            CreateCampaignCommand command = new(
                "حملة تعليم",
                "Education Campaign",
                "وصف الحملة",
                "Campaign Description",
                1000,
                DateTime.UtcNow.AddMonths(1),
                categoryId,
                Guid.NewGuid()
            );

            var handler = new CreateCampaignCommandHandler(
                campaignRepository.Object,
                unitOfWork.Object,
                timeProvider.Object,
                categoryRepository.Object
            );

            // Act
            var result = await handler.Handle(command, CancellationToken.None);

            // Assert
            result.Success.Should().BeTrue();
            result.Data.Should().NotBeNull();
            result.Data!.TitleEn.Should().Be("Education Campaign");

            campaignRepository.Verify(
                x => x.AddAsync(It.IsAny<Campaign>(), It.IsAny<CancellationToken>()),
                Times.Once
            );

            unitOfWork.Verify(
                x => x.CompleteAsync(It.IsAny<CancellationToken>()),
                Times.Once
            );
        }
    }
}
