using PersonalFinanceAPI.Common;
using PersonalFinanceAPI.Dtos;

namespace PersonalFinanceAPI.Services;

public interface ICategoryService
{
    Task<List<CategoryResponse>> GetAllAsync();
    Task<ServiceResult<CategoryResponse>> GetByIdAsync(int id);
    Task<ServiceResult<CategoryResponse>> CreateAsync(CategoryRequest request);
    Task<ServiceResult<CategoryResponse>> UpdateAsync(int id, CategoryRequest request);
    Task<ServiceResult> DeleteAsync(int id);
}