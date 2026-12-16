using Application.Abstractions.Interfaces;
using Application.Abstractions.Repositories;
using Application.Features.Campaigns.UpdateCampaign;
using Domain.Entities;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;

namespace DonationHub.UnitTests.Application
{
    public class UpdateCampaignCommandHandlerTests
    {
        [Fact]
        public async Task Handle_WhenCampaignDoesNotExist_ShouldReturnNotFoundAndNotSave()
        {
            // Arrange
            var campaignRepository = new Mock<IGenericRepository<Campaign>>();
            var categoryRepository = new Mock<IGenericRepository<Category>>();
            var unitOfWork = new Mock<IUnitOfWork>();
            var timeProvider = new Mock<TimeProvider>();

            Guid campaignId = Guid.NewGuid();

            campaignRepository
                .Setup(x => x.GetByIdAsync(campaignId, It.IsAny<CancellationToken>()))
                .ReturnsAsync((Campaign?)null);

            var handler = new UpdateCampaignCommandHandler(
                campaignRepository.Object,
                unitOfWork.Object,
                categoryRepository.Object,
                timeProvider.Object
            );

            UpdateCampaignCommand command = new(
                campaignId,
                "حملة تعليم",
                "Education Campaign",
                "وصف الحملة",
                "Campaign Description",
                2000,
                DateTime.UtcNow.AddMonths(1),
                Guid.NewGuid(),
                []
            );

            // Act
            var result = await handler.Handle(command, CancellationToken.None);

            // Assert
            result.Success.Should().BeFalse();
            result.Error!.Code.Should().Be("Campaign.NotFound");

            categoryRepository.Verify(
                x => x.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
                Times.Never
            );

            unitOfWork.Verify(
                x => x.CompleteAsync(It.IsAny<CancellationToken>()),
                Times.Never
            );
        }

        [Fact]
        public async Task Handle_WhenDataIsValid_ShouldUpdateCampaignAndSave()
        {
            // Arrange
            var campaignRepository = new Mock<IGenericRepository<Campaign>>();
            var categoryRepository = new Mock<IGenericRepository<Category>>();
            var unitOfWork = new Mock<IUnitOfWork>();
            var timeProvider = new Mock<TimeProvider>();

            DateTime now = DateTime.UtcNow;
            byte[] rowVersion = [1, 2, 3];

            Category category = Category.Create(
                "تعليم",
                "Education",
                "وصف",
                "Description",
                now
            );

            Campaign campaign = Campaign.Create(
                "حملة قديمة",
                "Old Campaign",
                "وصف قديم",
                "Old Description",
                1000,
                now.AddMonths(2),
                category.Id,
                Guid.NewGuid(),
                now
            );

            campaignRepository
                .Setup(x => x.GetByIdAsync(campaign.Id, It.IsAny<CancellationToken>()))
                .ReturnsAsync(campaign);

            categoryRepository
                .Setup(x => x.GetByIdAsync(category.Id, It.IsAny<CancellationToken>()))
                .ReturnsAsync(category);

            timeProvider
                .Setup(x => x.GetUtcNow())
                .Returns(new DateTimeOffset(now));

            unitOfWork
                .Setup(x => x.CompleteAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(1);

            UpdateCampaignCommand command = new(
                campaign.Id,
                "حملة جديدة",
                "New Campaign",
                "وصف جديد",
                "New Description",
                2000,
                now.AddMonths(3),
                category.Id,
                rowVersion
            );

            var handler = new UpdateCampaignCommandHandler(
                campaignRepository.Object,
                unitOfWork.Object,
                categoryRepository.Object,
                timeProvider.Object
            );

            // Act
            var result = await handler.Handle(command, CancellationToken.None);

            // Assert
            result.Success.Should().BeTrue();
            result.Data!.TitleEn.Should().Be("New Campaign");
            result.Data.GoalAmount.Should().Be(2000);

            unitOfWork.Verify(
                x => x.CompleteAsync(It.IsAny<CancellationToken>()),
                Times.Once
            );

            campaignRepository.Verify(
                x => x.SetOriginalRowVersion(campaign, rowVersion),
                Times.Once
            );
        }

        [Fact]
        public async Task Handle_WhenConcurrencyConflictOccurs_ShouldReturnConflict()
        {
            // Arrange
            var campaignRepository = new Mock<IGenericRepository<Campaign>>();
            var categoryRepository = new Mock<IGenericRepository<Category>>();
            var unitOfWork = new Mock<IUnitOfWork>();
            var timeProvider = new Mock<TimeProvider>();

            DateTime now = DateTime.UtcNow;

            Category category = Category.Create(
                "تعليم", "Education", "وصف", "Description", now);

            Campaign campaign = Campaign.Create(
                "حملة قديمة",
                "Old Campaign",
                "وصف قديم",
                "Old Description",
                1000,
                now.AddMonths(2),
                category.Id,
                Guid.NewGuid(),
                now
            );

            campaignRepository
                .Setup(x => x.GetByIdAsync(campaign.Id, It.IsAny<CancellationToken>()))
                .ReturnsAsync(campaign);

            categoryRepository
                .Setup(x => x.GetByIdAsync(category.Id, It.IsAny<CancellationToken>()))
                .ReturnsAsync(category);

            timeProvider
                .Setup(x => x.GetUtcNow())
                .Returns(new DateTimeOffset(now));

            unitOfWork
                .Setup(x => x.CompleteAsync(It.IsAny<CancellationToken>()))
                .ThrowsAsync(new DbUpdateConcurrencyException());

            UpdateCampaignCommand command = new(
                campaign.Id,
                "حملة جديدة",
                "New Campaign",
                "وصف جديد",
                "New Description",
                2000,
                now.AddMonths(3),
                category.Id,
                [1, 2, 3]
            );

            var handler = new UpdateCampaignCommandHandler(
                campaignRepository.Object,
                unitOfWork.Object,
                categoryRepository.Object,
                timeProvider.Object
            );

            // Act
            var result = await handler.Handle(command, CancellationToken.None);

            // Assert
            result.Success.Should().BeFalse();
            result.Error!.Code.Should().Be("Campaign.ConcurrencyConflict");
            unitOfWork.Verify(
                x => x.CompleteAsync(It.IsAny<CancellationToken>()),
                Times.Once
            );
        }


    }
}
