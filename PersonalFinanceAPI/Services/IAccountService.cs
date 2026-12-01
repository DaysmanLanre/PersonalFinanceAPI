using PersonalFinanceAPI.Common;
using PersonalFinanceAPI.Dtos;

namespace PersonalFinanceAPI.Services;

public interface IAccountService
{
    Task<List<AccountResponse>> GetAllAsync();
    Task<ServiceResult<AccountResponse>> GetByIdAsync(int id);
    Task<ServiceResult<AccountResponse>> CreateAsync(CreateAccountRequest request);
    Task<ServiceResult<AccountResponse>> UpdateAsync(int id, UpdateAccountRequest request);
    Task<ServiceResult> DeleteAsync(int id);
    Task<List<AccountBalanceResponse>> GetBalancesAsync();
}