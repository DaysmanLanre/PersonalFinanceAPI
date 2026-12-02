using Microsoft.AspNetCore.Mvc;
using PersonalFinanceAPI.Dtos;
using PersonalFinanceAPI.Extensions;
using PersonalFinanceAPI.Services;

namespace PersonalFinanceAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriesController(ICategoryService categoryService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<CategoryResponse>>> GetAll()
        => Ok(await categoryService.GetAllAsync());

    [HttpGet("{id:int}", Name = "GetCategoryById")]
    public async Task<ActionResult<CategoryResponse>> GetById(int id)
    {
        var result = await categoryService.GetByIdAsync(id);
        return result.IsSuccess ? Ok(result.Value) : this.ToProblem(result);
    }

    [HttpPost]
    public async Task<ActionResult<CategoryResponse>> Create(CategoryRequest request)
    {
        var result = await categoryService.CreateAsync(request);

        if (!result.IsSuccess)
            return this.ToProblem(result);

        return CreatedAtRoute("GetCategoryById", new { id = result.Value!.Id }, result.Value);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<CategoryResponse>> Update(int id, CategoryRequest request)
    {
        var result = await categoryService.UpdateAsync(id, request);
        return result.IsSuccess ? Ok(result.Value) : this.ToProblem(result);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await categoryService.DeleteAsync(id);
        return result.IsSuccess ? NoContent() : this.ToProblem(result);
    }
}