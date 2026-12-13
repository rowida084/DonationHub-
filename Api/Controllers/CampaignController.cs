using Api.Extensions;
using Application.Common;
using Application.Features.Campaigns.CreateCampaign;
using Application.Features.Campaigns.DeleteCampaign;
using Application.Features.Campaigns.DTOs;
using Application.Features.Campaigns.GetCampaignById;
using Application.Features.Campaigns.GetCampaigns;
using Application.Features.Campaigns.GetSuccessCampaignsStories;
using Application.Features.Campaigns.UpdateCampaign;
using Domain.Constatnts;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{

    [ApiController]
    [Route("api/v1/campaigns")]
    [Authorize(Roles = ApplicationRoles.Admin)]
    public class CampaignController : ControllerBase
    {
        private readonly IMediator _mediator;
        public CampaignController(IMediator mediator)
        {
            _mediator = mediator;
        }
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateCampaignRequest request,CancellationToken ct)
        {
            Guid userId = User.GetUserId();
            CreateCampaignCommand command = new(
             request.TitleAr,
             request.TitleEn,
             request.DescriptionAr,
             request.DescriptionEn,
             request.GoalAmount,
             request.EndDate,
             request.CategoryId,
             userId);
            ResultOfT<CampaignResponse> result = await _mediator.Send(command, ct);
            if (result.Success)
            {
                return CreatedAtAction(nameof(GetById),new { id = result.Data!.Id },result.Data);
            }
            return this.ToProblemDetails(result.Error!);
        }

        [HttpGet("{id:guid}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetById(Guid id,CancellationToken ct)
        {
            string acceptLanguage = Request.Headers["Accept-Language"].ToString();
            string language = acceptLanguage.StartsWith("ar", StringComparison.OrdinalIgnoreCase)
                ? "ar": "en";
            ResultOfT<GetCampaignByIdResponse> response = 
                await _mediator.Send(new GetCampaignByIdQuery(id, language),ct);
            if(!response.Success)
            {
                return this.ToProblemDetails(response.Error!);
            }
            return Ok(response.Data);
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateCampaignRequest request, CancellationToken ct)
        { 
                UpdateCampaignCommand command = new(
                    id,
                    request.TitleAr,
                    request.TitleEn,
                    request.DescriptionAr,
                    request.DescriptionEn,
                    request.GoalAmount,
                    request.EndDate,
                    request.CategoryId,
                    request.RowVersion
                );

                ResultOfT<CampaignResponse> response = await _mediator.Send(command, ct);

                if (!response.Success)
                {
                    return this.ToProblemDetails(response.Error!);
                }

                return Ok(response.Data);
            }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid Id, CancellationToken ct)
        {
            Result result = await _mediator.Send(new DeleteCampaignCommand(Id) ,ct);
            if (!result.Success)
            {
                return this.ToProblemDetails(result.Error!);
            }
            return NoContent();
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetAll(CancellationToken ct)
        {
            string acceptLanguage = Request.Headers["Accept-Language"].ToString();

            string language = acceptLanguage.StartsWith("ar", StringComparison.OrdinalIgnoreCase)
                ? "ar" : "en";

            ResultOfT<List<GetCampaignsResponse>> response =
                await _mediator.Send(new GetCampaignsQuery(language), ct);

            if (!response.Success)
                return this.ToProblemDetails(response.Error!);

            return Ok(response.Data);
        }

        [HttpGet("success-stories")]
        [AllowAnonymous]
        public async Task<IActionResult> GetSuccessStories(CancellationToken ct)
        {
            string acceptLanguage = Request.Headers["Accept-Language"].ToString();

            string language = acceptLanguage.StartsWith("ar", StringComparison.OrdinalIgnoreCase)
                ? "ar" : "en";

            ResultOfT<List<GetCampaignsResponse>> response =
                await _mediator.Send(new GetSuccessStoriesQuery(language), ct);

            if (!response.Success)
                return this.ToProblemDetails(response.Error!);

            return Ok(response.Data);
        }
    }
    }
