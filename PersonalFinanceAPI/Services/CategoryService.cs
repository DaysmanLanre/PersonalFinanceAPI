using Microsoft.EntityFrameworkCore;
using PersonalFinanceAPI.Common;
using PersonalFinanceAPI.DataAccess;
using PersonalFinanceAPI.Dtos;
using PersonalFinanceAPI.Entities;

namespace PersonalFinanceAPI.Services;

public class CategoryService(FinanceDbContext dbContext) : ICategoryService
{
    public async Task<List<CategoryResponse>> GetAllAsync()
    {
        return await dbContext.Categories
            .OrderBy(category => category.Name)
            .Select(category => new CategoryResponse { Id = category.Id, Name = category.Name })
            .ToListAsync();
    }

    public async Task<ServiceResult<CategoryResponse>> GetByIdAsync(int id)
    {
        var category = await dbContext.Categories.FindAsync(id);

        if (category is null)
            return ServiceResult<CategoryResponse>.Fail(
                ServiceError.NotFound, $"A category with ID {id} was not found.");

        return ServiceResult<CategoryResponse>.Success(ToResponse(category));
    }

    public async Task<ServiceResult<CategoryResponse>> CreateAsync(CategoryRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            return ServiceResult<CategoryResponse>.Fail(
                ServiceError.Validation, "Category name cannot be empty.");

        var nameExists = await dbContext.Categories
            .AnyAsync(category => category.Name == request.Name);

        if (nameExists)
            return ServiceResult<CategoryResponse>.Fail(
                ServiceError.Conflict, $"A category named {request.Name} already exists.");

        var category = new Category { Name = request.Name };
        dbContext.Categories.Add(category);
        await dbContext.SaveChangesAsync();

        return ServiceResult<CategoryResponse>.Success(ToResponse(category));
    }

    public async Task<ServiceResult<CategoryResponse>> UpdateAsync(int id, CategoryRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            return ServiceResult<CategoryResponse>.Fail(
                ServiceError.Validation, "Category name cannot be empty.");

        var category = await dbContext.Categories.FindAsync(id);

        if (category is null)
            return ServiceResult<CategoryResponse>.Fail(
                ServiceError.NotFound, $"A category with ID {id} was not found.");

        var nameExists = await dbContext.Categories
            .AnyAsync(existing => existing.Id != id && existing.Name == request.Name);

        if (nameExists)
            return ServiceResult<CategoryResponse>.Fail(
                ServiceError.Conflict, $"A category named {request.Name} already exists.");

        category.Name = request.Name;
        await dbContext.SaveChangesAsync();

        return ServiceResult<CategoryResponse>.Success(ToResponse(category));
    }

    public async Task<ServiceResult> DeleteAsync(int id)
    {
        var category = await dbContext.Categories.FindAsync(id);

        if (category is null)
            return ServiceResult.Fail(
                ServiceError.NotFound, $"A category with ID {id} was not found.");

        var inUse = await dbContext.Transactions
            .AnyAsync(transaction => transaction.CategoryId == id);

        if (inUse)
            return ServiceResult.Fail(
                ServiceError.Conflict, "This category is used by transactions and cannot be deleted.");

        dbContext.Categories.Remove(category);
        await dbContext.SaveChangesAsync();

        return ServiceResult.Success();
    }

    private static CategoryResponse ToResponse(Category category) => new()
    {
        Id = category.Id,
        Name = category.Name
    };
}