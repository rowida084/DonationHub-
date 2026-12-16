using Domain.Entities;
using FluentAssertions;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.UnitTests.Domain
{
    public class CategoryTests
    {
        [Fact]
        public void Delete_WhenCategoryHasCampaigns_ShouldThrowInvalidOperationException()
        {
            // Arrange
            var category = Category.Create(
                "تعليم",
                "Education",
                "وصف عربي",
                "English description",
                DateTime.UtcNow
            );

            // Act
            Action act = () => category.Delete(true, DateTime.UtcNow);

            // Assert
            act.Should().Throw<InvalidOperationException>();
        }

        [Fact]
        public void Delete_WhenCategoryHasNoCampaigns_ShouldSoftDeleteCategory()
        {
            // Arrange
            var category = Category.Create(
                "تعليم",
                "Education",
                "وصف عربي",
                "English description",
                DateTime.UtcNow
            );

            var deletedAt = DateTime.UtcNow;

            // Act
            category.Delete(false, deletedAt);

            // Assert
            category.IsDeleted.Should().BeTrue();
            category.DeletedAtUtc.Should().Be(deletedAt);
        }

        [Fact]
        public void Update_WhenDataIsValid_ShouldUpdateCategoryDetails()
        {
            // Arrange
            var category = Category.Create(
                "تعليم",
                "Education",
                "وصف قديم",
                "Old description",
                DateTime.UtcNow
            );

            var updatedAt = DateTime.UtcNow.AddDays(1);

            // Act
            category.Update(
                "صحة",
                "Healthcare",
                "وصف جديد",
                "New description",
                updatedAt
            );

            // Assert
            category.NameAr.Should().Be("صحة");
            category.NameEn.Should().Be("Healthcare");
            category.DescriptionAr.Should().Be("وصف جديد");
            category.DescriptionEn.Should().Be("New description");
            category.UpdatedAt.Should().Be(updatedAt);
        }

        [Theory]
        [InlineData("", "Healthcare")]
        [InlineData("صحة", "")]
        public void Update_WhenNameIsEmpty_ShouldThrowArgumentException(
            string nameAr, string nameEn)
        {
            // Arrange
            var category = Category.Create(
                "تعليم",
                "Education",
                "وصف",
                "Description",
                DateTime.UtcNow
            );

            // Act
            Action act = () => category.Update(
                nameAr,
                nameEn,
                "وصف جديد",
                "New description",
                DateTime.UtcNow
            );

            // Assert
            act.Should().Throw<ArgumentException>();
        }

        [Theory]
        [InlineData("Arabic")]
        [InlineData("English")]
        public void Update_WhenNameExceedsMaxLength_ShouldThrowArgumentException(string language)
        {
            // Arrange
            var category = Category.Create(
                "تعليم",
                "Education",
                "وصف",
                "Description",
                DateTime.UtcNow
            );

            var longName = new string('A', 101);
            var nameAr = language == "Arabic" ? longName : "صحة";
            var nameEn = language == "English" ? longName : "Healthcare";

            // Act
            Action act = () => category.Update(
                nameAr,
                nameEn,
                "وصف جديد",
                "New description",
                DateTime.UtcNow
            );

            // Assert
            act.Should().Throw<ArgumentException>();
        }

        [Theory]
        [InlineData("", "Education")]
        [InlineData("تعليم", "")]
        public void Create_WhenNameIsEmpty_ShouldThrowArgumentException(string nameAr, string nameEn)
        {
            // Arrange & Act
            Action act = () => Category.Create(
                nameAr,
                nameEn,
                "وصف",
                "Description",
                DateTime.UtcNow
            );

            // Assert
            act.Should().Throw<ArgumentException>();
        }

        [Theory]
        [InlineData("Arabic")]
        [InlineData("English")]
        public void Create_WhenNameExceedsMaxLength_ShouldThrowArgumentException(string language)
        {
            // Arrange
            var longName = new string('A', 101);

            var nameAr = language == "Arabic" ? longName : "تعليم";
            var nameEn = language == "English" ? longName : "Education";

            // Act
            Action act = () => Category.Create(
                nameAr,
                nameEn,
                "وصف",
                "Description",
                DateTime.UtcNow
            );

            // Assert
            act.Should().Throw<ArgumentException>();
        }


    }
}
