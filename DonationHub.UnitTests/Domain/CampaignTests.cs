using Domain.Entities;
using Domain.Exceptions;
using DonationHub.Domain.Entities;
using FluentAssertions;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.UnitTests.Domain
{
    public class CampaignTests
    {
        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void Create_WhenEndDateIsNotFuture_ShouldThrowCampaignEndDateInPastException(int daysOffset)
        {

            // Arrange
            DateTime currentTime = new DateTime(2026, 12, 15);
            DateTime endDate = currentTime.AddDays(daysOffset);

            // Act
            Action act = () => Campaign.Create(
                "حملة تعليم",
                "Education Campaign",
                "وصف الحملة",
                "Campaign description",
                100,
                endDate,
                Guid.NewGuid(),
                Guid.NewGuid(),
                currentTime
            );
            // Assert
            act.Should().Throw<CampaignEndDateInPastException>();
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-100)]
        [InlineData(1000001)]
        public void Create_WhenAmountIsOutOfRange_ShouldThrowArgumentException(
    decimal amount)
        {
            // Arrange
            Guid campaignId = Guid.NewGuid();
            Guid donorUserId = Guid.NewGuid();
            DateTime currentTime = new DateTime(2026, 12, 15);

            // Act
            Action act = () => Donation.Create(
                campaignId,
                donorUserId,
                amount,
                currentTime
            );

            // Assert
            act.Should().Throw<ArgumentException>();
        }

        [Fact]
        public void AddDonation_WhenDonationIsNull_ShouldThrowArgumentNullException()
        {
            // Arrange
            DateTime currentTime = new DateTime(2026, 12, 15);

            Campaign campaign = Campaign.Create(
                "حملة تعليم",
                "Education Campaign",
                "وصف الحملة",
                "Campaign description",
                1000,
                currentTime.AddMonths(1),
                Guid.NewGuid(),
                Guid.NewGuid(),
                currentTime
            );

            // Act
            Action act = () => campaign.AddDonation(null!, currentTime);

            // Assert
            act.Should().Throw<ArgumentNullException>();
        }

        [Fact]
        public void AddDonation_WhenDonationIsNotSucceeded_ShouldThrowInvalidOperationException()
        {
            // Arrange
            DateTime currentTime = new DateTime(2026, 12, 15);

            Guid campaignId = Guid.NewGuid();

            Campaign campaign = Campaign.Create(
                "حملة تعليم",
                "Education Campaign",
                "وصف الحملة",
                "Campaign description",
                1000,
                currentTime.AddMonths(1),
                campaignId,
                Guid.NewGuid(),
                currentTime
            );

            Donation donation = Donation.Create(
                campaignId,
                Guid.NewGuid(),
                100,
                currentTime
            );

            // Act
            Action act = () => campaign.AddDonation(donation, currentTime);

            // Assert
            act.Should().Throw<InvalidOperationException>();
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-100)]
        public void UpdateGoalAmount_WhenAmountIsZeroOrNegative_ShouldThrowCampaignInvalidGoalAmountException(decimal newGoalAmount)
        {
            // Arrange
            DateTime currentTime = new DateTime(2026, 12, 15);

            Campaign campaign = Campaign.Create(
                "حملة تعليم",
                "Education Campaign",
                "وصف الحملة",
                "Campaign description",
                1000,
                currentTime.AddMonths(1),
                Guid.NewGuid(),
                Guid.NewGuid(),
                currentTime
            );

            // Act
            Action act = () => campaign.UpdateGoalAmount(newGoalAmount);

            // Assert
            act.Should().Throw<CampaignInvalidGoalAmountException>();
        }

        [Fact]
        public void UpdateGoalAmount_WhenAmountIsValid_ShouldUpdateGoalAmount()
        {
            // Arrange
            DateTime currentTime = new DateTime(2026, 12, 15);

            Campaign campaign = Campaign.Create(
                "حملة تعليم",
                "Education Campaign",
                "وصف الحملة",
                "Campaign description",
                1000,
                currentTime.AddMonths(1),
                Guid.NewGuid(),
                Guid.NewGuid(),
                currentTime
            );

            // Act
            campaign.UpdateGoalAmount(2000);

            // Assert
            campaign.GoalAmount.Should().Be(2000);
        }

        [Fact]
        public void ChangeCampaignStatus_WhenCampaignIsActive_ShouldChangeStatusToCompleted()
        {
            // Arrange
            DateTime currentTime = new DateTime(2026, 12, 15);

            Campaign campaign = Campaign.Create(
                "حملة تعليم",
                "Education Campaign",
                "وصف الحملة",
                "Campaign description",
                1000,
                currentTime.AddMonths(1),
                Guid.NewGuid(),
                Guid.NewGuid(),
                currentTime
            );

            // Act
            campaign.ChangeCampaignStatus(CampaignStatus.Completed);

            // Assert
            campaign.Status.Should().Be(CampaignStatus.Completed);
        }

        [Fact]
        public void ChangeCampaignStatus_WhenNewStatusIsExpired_ShouldChangeStatusToExpired()
        {
            // Arrange
            DateTime currentTime = new DateTime(2026, 12, 15);

            Campaign campaign = Campaign.Create(
                "حملة تعليم",
                "Education Campaign",
                "وصف الحملة",
                "Campaign description",
                1000,
                currentTime.AddMonths(1),
                Guid.NewGuid(),
                Guid.NewGuid(),
                currentTime
            );

            // Act
            campaign.ChangeCampaignStatus(CampaignStatus.Expired);

            // Assert
            campaign.Status.Should().Be(CampaignStatus.Expired);
        }

        [Theory]
        [InlineData(CampaignStatus.Completed)]
        [InlineData(CampaignStatus.Expired)]
        public void ChangeCampaignStatus_WhenCampaignIsInTerminalState_ShouldThrowInvalidOperationException(
    CampaignStatus terminalStatus)
        {
            // Arrange
            DateTime currentTime = new DateTime(2026, 12, 15);

            Campaign campaign = Campaign.Create(
                "حملة تعليم",
                "Education Campaign",
                "وصف الحملة",
                "Campaign description",
                1000,
                currentTime.AddMonths(1),
                Guid.NewGuid(),
                Guid.NewGuid(),
                currentTime
            );

            campaign.ChangeCampaignStatus(terminalStatus);

            // Act
            Action act = () => campaign.ChangeCampaignStatus(CampaignStatus.Completed);

            // Assert
            act.Should().Throw<InvalidOperationException>();
        }

        [Fact]
        public void ChangeCampaignStatus_WhenNewStatusIsActive_ShouldThrowArgumentException()
        {
            // Arrange
            DateTime currentTime = new DateTime(2026, 12, 15);

            Campaign campaign = Campaign.Create(
                "حملة تعليم",
                "Education Campaign",
                "وصف الحملة",
                "Campaign description",
                1000,
                currentTime.AddMonths(1),
                Guid.NewGuid(),
                Guid.NewGuid(),
                currentTime
            );

            // Act
            Action act = () => campaign.ChangeCampaignStatus(CampaignStatus.Active);

            // Assert
            act.Should().Throw<ArgumentException>();
        }

        [Fact]
        public void SoftDelete_ShouldMarkCampaignAsDeletedAndSetDeletedAt()
        {
            // Arrange
            DateTime currentTime = new DateTime(2026, 12, 15);

            Campaign campaign = Campaign.Create(
                "حملة تعليم",
                "Education Campaign",
                "وصف الحملة",
                "Campaign description",
                1000,
                currentTime.AddMonths(1),
                Guid.NewGuid(),
                Guid.NewGuid(),
                currentTime
            );

            DateTime deletedAt = currentTime.AddDays(1);

            // Act
            campaign.SoftDelete(deletedAt);

            // Assert
            campaign.IsDeleted.Should().BeTrue();
            campaign.DeletedAtUtc.Should().Be(deletedAt);
        }

        [Theory]
        [InlineData(CampaignStatus.Completed)]
        [InlineData(CampaignStatus.Expired)]
        public void Update_WhenCampaignIsNotActive_ShouldThrowCampaignNotActiveException(
    CampaignStatus campaignStatus)
        {
            // Arrange
            DateTime currentTime = new DateTime(2026, 12, 15);

            Campaign campaign = Campaign.Create(
                "حملة تعليم",
                "Education Campaign",
                "وصف الحملة",
                "Campaign description",
                1000,
                currentTime.AddMonths(1),
                Guid.NewGuid(),
                Guid.NewGuid(),
                currentTime
            );

            campaign.ChangeCampaignStatus(campaignStatus);

            // Act
            Action act = () => campaign.Update(
                "حملة جديدة",
                "New Campaign",
                "وصف جديد",
                "New Description",
                2000,
                currentTime.AddMonths(2),
                Guid.NewGuid(),
                currentTime
            );

            // Assert
            act.Should().Throw<CampaignNotActiveException>();
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-100)]
        public void Update_WhenGoalAmountIsInvalid_ShouldThrowCampaignInvalidGoalAmountException(
    decimal goalAmount)
        {
            // Arrange
            DateTime currentTime = new DateTime(2026, 12, 15);

            Campaign campaign = Campaign.Create(
                "حملة تعليم",
                "Education Campaign",
                "وصف الحملة",
                "Campaign description",
                1000,
                currentTime.AddMonths(1),
                Guid.NewGuid(),
                Guid.NewGuid(),
                currentTime
            );

            // Act
            Action act = () => campaign.Update(
                "حملة جديدة",
                "New Campaign",
                "وصف جديد",
                "New Description",
                goalAmount,
                currentTime.AddMonths(2),
                Guid.NewGuid(),
                currentTime
            );

            // Assert
            act.Should().Throw<CampaignInvalidGoalAmountException>();
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void Update_WhenEndDateIsNotFuture_ShouldThrowCampaignEndDateInPastException(
    int daysOffset)
        {
            // Arrange
            DateTime currentTime = new DateTime(2026, 12, 15);

            Campaign campaign = Campaign.Create(
                "حملة تعليم",
                "Education Campaign",
                "وصف الحملة",
                "Campaign description",
                1000,
                currentTime.AddMonths(1),
                Guid.NewGuid(),
                Guid.NewGuid(),
                currentTime
            );

            DateTime endDate = currentTime.AddDays(daysOffset);

            // Act
            Action act = () => campaign.Update(
                "حملة جديدة",
                "New Campaign",
                "وصف جديد",
                "New Description",
                2000,
                endDate,
                Guid.NewGuid(),
                currentTime
            );

            // Assert
            act.Should().Throw<CampaignEndDateInPastException>();
        }

        [Fact]
        public void Update_WhenAllDataIsValid_ShouldUpdateCampaignDetails()
        {
            // Arrange
            DateTime currentTime = new DateTime(2026, 12, 15);

            Campaign campaign = Campaign.Create(
                "حملة تعليم",
                "Education Campaign",
                "وصف الحملة",
                "Campaign description",
                1000,
                currentTime.AddMonths(1),
                Guid.NewGuid(),
                Guid.NewGuid(),
                currentTime
            );

            Guid newCategoryId = Guid.NewGuid();
            DateTime newEndDate = currentTime.AddMonths(2);

            // Act
            campaign.Update(
                "حملة جديدة",
                "New Campaign",
                "وصف جديد",
                "New Description",
                2000,
                newEndDate,
                newCategoryId,
                currentTime.AddDays(1)
            );

            // Assert
            campaign.TitleAr.Should().Be("حملة جديدة");
            campaign.TitleEn.Should().Be("New Campaign");
            campaign.DescriptionAr.Should().Be("وصف جديد");
            campaign.DescriptionEn.Should().Be("New Description");
            campaign.GoalAmount.Should().Be(2000);
            campaign.EndDate.Should().Be(newEndDate);
            campaign.CategoryId.Should().Be(newCategoryId);
            campaign.UpdatedAt.Should().Be(currentTime.AddDays(1));
        }

        [Theory]
        [InlineData(CampaignStatus.Completed)]
        [InlineData(CampaignStatus.Expired)]
        public void EnsureCanReceiveDonation_WhenCampaignIsNotActive_ShouldThrowCampaignNotActiveException(
    CampaignStatus campaignStatus)
        {
            // Arrange
            DateTime currentTime = new DateTime(2026, 12, 15);

            Campaign campaign = Campaign.Create(
                "حملة تعليم",
                "Education Campaign",
                "وصف الحملة",
                "Campaign description",
                1000,
                currentTime.AddMonths(1),
                Guid.NewGuid(),
                Guid.NewGuid(),
                currentTime
            );

            campaign.ChangeCampaignStatus(campaignStatus);

            // Act
            Action act = () => campaign.EnsureCanReceiveDonation(currentTime);

            // Assert
            act.Should().Throw<CampaignNotActiveException>();
        }

        [Fact]
        public void EnsureCanReceiveDonation_WhenCampaignIsActiveAndNotExpired_ShouldNotThrowException()
        {
            // Arrange
            DateTime currentTime = new DateTime(2026, 12, 15);

            Campaign campaign = Campaign.Create(
                "حملة تعليم",
                "Education Campaign",
                "وصف الحملة",
                "Campaign description",
                1000,
                currentTime.AddMonths(1),
                Guid.NewGuid(),
                Guid.NewGuid(),
                currentTime
            );

            // Act
            Action act = () => campaign.EnsureCanReceiveDonation(currentTime);

            // Assert
            act.Should().NotThrow();
        }


        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void EnsureCanReceiveDonation_WhenCampaignIsExpired_ShouldThrowCampaignExpiredException(
    int daysOffset)
        {
            // Arrange
            DateTime currentTime = new DateTime(2026, 12, 15);

            Campaign campaign = Campaign.Create(
                "حملة تعليم",
                "Education Campaign",
                "وصف الحملة",
                "Campaign description",
                1000,
                currentTime.AddDays(daysOffset),
                Guid.NewGuid(),
                Guid.NewGuid(),
                currentTime.AddDays(-2)
            );

            // Act
            Action act = () => campaign.EnsureCanReceiveDonation(currentTime);

            // Assert
            act.Should().Throw<CampaignExpiredException>();
        }

        [Fact]
        public void Create_WhenCampaignIdIsEmpty_ShouldThrowArgumentException()
        {
            // Arrange
            Guid donorUserId = Guid.NewGuid();
            DateTime currentTime = new DateTime(2026, 12, 15);

            // Act
            Action act = () => Donation.Create(
                Guid.Empty,
                donorUserId,
                100,
                currentTime
            );

            // Assert
            act.Should().Throw<ArgumentException>();
        }

        [Fact]
        public void Create_WhenDonorUserIdIsEmpty_ShouldThrowArgumentException()
        {
            // Arrange
            Guid campaignId = Guid.NewGuid();
            DateTime currentTime = new DateTime(2026, 12, 15);

            // Act
            Action act = () => Donation.Create(
                campaignId,
                Guid.Empty,
                100,
                currentTime
            );

            // Assert
            act.Should().Throw<ArgumentException>();
        }
    }
}
