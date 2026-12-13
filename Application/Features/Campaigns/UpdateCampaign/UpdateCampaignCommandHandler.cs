using Application.Abstractions.Interfaces;
using Application.Abstractions.Repositories;
using Application.Common;
using Application.Features.Campaigns.DTOs;
using Domain.Entities;
using Domain.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Campaigns.UpdateCampaign
{
    public class UpdateCampaignCommandHandler : IRequestHandler<UpdateCampaignCommand, ResultOfT<CampaignResponse>>
    {
        private readonly IGenericRepository<Campaign> _campaignRepository;
        private readonly IGenericRepository<Category> _categoryRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly TimeProvider _timeProvider;
        public UpdateCampaignCommandHandler(IGenericRepository<Campaign> campaignRepository, IUnitOfWork unitOfWork,
            IGenericRepository<Category> categoryRepository
            , TimeProvider timeProvider)
        {
            _campaignRepository = campaignRepository;
            _categoryRepository = categoryRepository;
            _unitOfWork = unitOfWork;
            _timeProvider = timeProvider;
        }
        public async Task<ResultOfT<CampaignResponse>> Handle(UpdateCampaignCommand request, CancellationToken cancellationToken)
        {
            Campaign? campaign = await _campaignRepository.GetByIdAsync(request.Id, cancellationToken);
            if (campaign == null)
            {
                return ResultOfT<CampaignResponse>.Failed(new Error("Campaign.NotFound", "Campaign not found.",
                        ErrorType.NotFound));
            }
            Category? category = await _categoryRepository.GetByIdAsync(request.CategoryId, cancellationToken);
            if (category == null)
            {
                return ResultOfT<CampaignResponse>.Failed(new Error("Category.NotFound", "Category not found.",
                    ErrorType.NotFound));
            }
            DateTime currentDate = _timeProvider.GetUtcNow().UtcDateTime;
            _campaignRepository.SetOriginalRowVersion(campaign, request.RowVersion);
            try
            {
                campaign.Update(
                    request.TitleAr,
                    request.TitleEn,
                    request.DescriptionAr,
                    request.DescriptionEn,
                    request.GoalAmount,
                    request.EndDate,
                    request.CategoryId,
                    currentDate);
            }
            catch (CampaignNotActiveException)
            {
                return ResultOfT<CampaignResponse>.Failed(
                    new Error("Campaign.NotActive", "Campaign is not active.", ErrorType.Conflict));
            }
            catch (CampaignGoalBelowRaisedException)
            {
                return ResultOfT<CampaignResponse>.Failed(
                    new Error("Campaign.GoalBelowRaised", "Goal amount cannot be less than raised amount.", ErrorType.UnprocessableEntity));
            }
            catch (CampaignEndDateInPastException)
            {
                return ResultOfT<CampaignResponse>.Failed(
                    new Error("Campaign.EndDateInPast", "Campaign end date must be in the future.", ErrorType.Validation));
            }
            catch (CampaignInvalidGoalAmountException)
            {
                return ResultOfT<CampaignResponse>.Failed(
                    new Error("Validation.Failed", "Goal amount must be greater than zero.", ErrorType.Validation));
            }
   
            try
            {
                await _unitOfWork.CompleteAsync(cancellationToken);
            }
            catch (DbUpdateConcurrencyException)
            {
                return ResultOfT<CampaignResponse>.Failed(
                    new Error("Campaign.ConcurrencyConflict", "Campaign was modified by another user.",
                        ErrorType.Conflict));
            }
            CampaignResponse response = new CampaignResponse
            {
                Id = campaign.Id,
                TitleAr = campaign.TitleAr,
                TitleEn = campaign.TitleEn,
                DescriptionAr = campaign.DescriptionAr,
                DescriptionEn = campaign.DescriptionEn,
                EndDate = campaign.EndDate,
                GoalAmount = campaign.GoalAmount,
                CategoryId = campaign.CategoryId,
                RaisedAmount = campaign.RaisedAmount,
                Status = campaign.Status.ToString(),
                RowVersion = campaign.RowVersion,
            };
            return ResultOfT<CampaignResponse>.Succeeded(response);
        }
    }
}
