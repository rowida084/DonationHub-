using Domain.Entities.Contract;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class Category : ISoftDeletable
    {
        public Guid Id { get;private set; }
        public string? NameAr {  get; private set; }
        public string? NameEn { get; private set; }
        public string? DescriptionAr {  get; private set; }
        public string? DescriptionEn { get; private set; }
        public DateTime CreatedAt {  get; private set; }
        public DateTime UpdatedAt { get; private set; }
        public bool IsDeleted { get ; set ; }
        public DateTime? DeletedAtUtc { get ; set; }

        private Category() { }

        public static Category Create
            (string nameAr, string nameEn,string descriptionAr,
            string descriptionEn,DateTime createdAt)
        {
            if (string.IsNullOrWhiteSpace(nameAr))
                throw new ArgumentException("Arabic name is required.");
            if (nameAr.Length > 100)
                throw new ArgumentException("Arabic name cannot exceed 100 characters.");
            if (string.IsNullOrWhiteSpace(nameEn))
                throw new ArgumentException("English name is required.");
            if (nameEn.Length > 100)
                throw new ArgumentException("English name cannot exceed 100 characters.");

            return new Category
            {
                Id = Guid.NewGuid(),
                NameAr = nameAr,
                NameEn = nameEn,
                DescriptionAr = descriptionAr,
                DescriptionEn = descriptionEn,
                CreatedAt = createdAt,
                UpdatedAt = createdAt
            };
        }
        public void Delete(bool hasCampaigns,DateTime deletedAt)
        {
            if (hasCampaigns)
                throw new InvalidOperationException(
                    "Cannot delete a category that has campaigns.");

            this.IsDeleted = true;
            this.DeletedAtUtc = deletedAt;
        }

        public void Update(string nameAr ,string nameEn ,string? descriptionAr,
            string? descriptionEn,DateTime updatedAt)
        {
            if (string.IsNullOrWhiteSpace(nameAr))
                throw new ArgumentException("Arabic name is required.");
            if (nameAr.Length > 100)
                throw new ArgumentException("Arabic name cannot exceed 100 characters.");
            if (string.IsNullOrWhiteSpace(nameEn))
                throw new ArgumentException("English name is required.");
            if (nameEn.Length > 100)
                throw new ArgumentException("English name cannot exceed 100 characters.");

            this.NameAr = nameAr;
            this.NameEn=nameEn;
            this.DescriptionAr = descriptionAr;
            this.DescriptionEn = descriptionEn;
            this.UpdatedAt = updatedAt;
        }
           
    }
}
