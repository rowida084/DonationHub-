using Api.Extensions;
using Application.Common;
using Application.Features.Categories.CreateCategory;
using Application.Features.Categories.DeleteCategory;
using Application.Features.Categories.DTOs;
using Application.Features.Categories.GetAllCategories;
using Application.Features.Categories.GetCategoryById;
using Application.Features.Categories.UpdateCategory;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [ApiController]
    [Route("api/v1/categories")]
    public class CategoriesController : ControllerBase
    {
        private readonly IMediator _mediator;
        public CategoriesController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> CreateCategory
            ([FromBody] CreateCategoryCommand command, CancellationToken ct)
        {
            ResultOfT<CategoryResponse> response = await _mediator.Send(command, ct);
            if (response.Success)
            {
                return CreatedAtAction(
                    nameof(GetCategoryById),
                    new { id = response.Data!.Id },
                    response.Data
                );
            }

            return this.ToProblemDetails(response.Error!);
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> GetAllCategories(CancellationToken ct)
        {
            ResultOfT<List<CategoryResponse>> response =
                await _mediator.Send(new GetAllCategoriesQuery(), ct);

            return Ok(response.Data);
        }


        [AllowAnonymous]
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetCategoryById(Guid id, CancellationToken ct)
        {
            ResultOfT<CategoryResponse> category = await _mediator.Send(new GetCategoryByIdQuery(id), ct);
            if (category.Success)
            {
                return Ok(category.Data);
            }

            return this.ToProblemDetails(category.Error!);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> UpdateCategory
            (Guid id, [FromBody] UpdateCategoryCommand command, CancellationToken ct)
        {
            ResultOfT<CategoryResponse> response = await _mediator.Send(command with { Id = id }, ct);
            if (response.Success)
            {
                return Ok(response.Data);
            }

            return this.ToProblemDetails(response.Error!);
        }


        [Authorize(Roles = "Admin")]
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> DeleteCategory(Guid id, CancellationToken ct)
        {
            ResultOfT<bool> deleteResult =
                await _mediator.Send(new DeleteCategoryCommand(id), ct);
            if (deleteResult.Success)
            {
                return NoContent();
            }

            return this.ToProblemDetails(deleteResult.Error!);
        }
    }
}
