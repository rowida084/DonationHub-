using Application.Abstractions.Interfaces;
using Application.Abstractions.Repositories;
using Application.Common;
using Application.Features.Campaigns.DTOs;
using Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Campaigns.DeleteCampaign
{
    public class DeleteCampaignCommandHandler : IRequestHandler<DeleteCampaignCommand,Result>
    {
        private readonly IGenericRepository<Campaign> _campaignRepository;
        private readonly TimeProvider _timeProvider;
        private readonly IUnitOfWork _unitOfWork;
        public DeleteCampaignCommandHandler(IGenericRepository<Campaign> campaignRepository,
            IUnitOfWork unitOfWork,TimeProvider timeProvider)
        {
            _campaignRepository = campaignRepository;
            _unitOfWork = unitOfWork;
            _timeProvider = timeProvider;
        }

        public async Task<Result> Handle(DeleteCampaignCommand request, CancellationToken cancellationToken)
        {
            Campaign? campaign = await _campaignRepository.GetByIdAsync(request.Id, cancellationToken);
            if (campaign == null)
            {
                return Result.Failed(new Error("Campaign.NotFound", "Campaign not found.",
                     ErrorType.NotFound));
            }
            DateTime currentDate = _timeProvider.GetUtcNow().UtcDateTime;
            campaign.SoftDelete(currentDate);
            await _unitOfWork.CompleteAsync(cancellationToken);
            return Result.Succeeded();
        }
    }
}
