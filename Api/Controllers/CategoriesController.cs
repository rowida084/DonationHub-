using Application.Abstractions.Services;
using Application.Common;
using Application.Features.Categories.DTOs;
using Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ActionConstraints;
using Microsoft.AspNetCore.Mvc.Infrastructure;

namespace Api.Controllers
{
    [ApiController]
    [Route("api/v1/categories")]
    public class CategoriesController : ControllerBase
    {
        private readonly ICategoryService _categoryService;
        public CategoriesController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> CreateCategory([FromBody]CreateCategoryRequest request)
        {
            ResultOfT<CategoryResponse> response = await _categoryService.CreateCategoryAsync(request);
            if (response.Success)
            {
                return StatusCode(StatusCodes.Status201Created, response.Data);
            }
            return response.ErrorCode switch
            {
                "Category.InvalidData" => BadRequest(new { error = response.ErrorCode }),
                "Category.SaveFailed" => StatusCode(500, new { error = response.ErrorCode }),
                "Category.DuplicateName" => Conflict(new { error = response.ErrorCode }),
                _ => StatusCode(500)
            };
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> GetAllCategories()
        {
            List<CategoryResponse> responses= await _categoryService.GetAllCategoriesAsync();
            return Ok(responses);
        }

        [AllowAnonymous]
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetCategoryById(Guid id)
        {
            ResultOfT<CategoryResponse> category = await _categoryService.GetCategoryByIdAsync(id);
            if (category.Success)
                return Ok(category.Data);
            return NotFound(new {error=category.ErrorCode});
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> UpdateCategory(Guid id,UpdateCategoryRequest request)
        {
           ResultOfT<CategoryResponse>response= await _categoryService.UpdateCategoryAsync(id, request);
            if(response.Success)
            {
                return Ok(response.Data);
            }
            return response.ErrorCode switch
            {
                "Category.NotFound" => NotFound(new { error = response.ErrorCode }),
                "Category.InvalidData" => BadRequest(new { error = response.ErrorCode }),
                "Category.DuplicateName" => Conflict(new { error = response.ErrorCode }),
                "Category.SaveFailed" => StatusCode(500, new { error = response.ErrorCode }),
                _ => StatusCode(500)
            };
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> DeleteCategory(Guid id)
        {
          Result deleteResult=  await _categoryService.DeleteCategoryAsync(id);
            if (deleteResult.Success)
            {
                return NoContent();
            }
            return deleteResult.ErrorCode switch
            {
                "Category.NotFound" => NotFound(new { error = deleteResult.ErrorCode }),

                "Category.HasCampaigns" => Conflict(new { error = deleteResult.ErrorCode }),

                "Category.SaveFailed" => StatusCode(500, new { error = deleteResult.ErrorCode }),

                _ => StatusCode(500)
            };
        }
    }
}
