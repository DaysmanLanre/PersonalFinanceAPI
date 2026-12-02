using PersonalFinanceAPI.Common;
using PersonalFinanceAPI.Dtos;
using PersonalFinanceAPI.Entities;

namespace PersonalFinanceAPI.Services;

public interface ITransactionService
{
    Task<List<TransactionResponse>> GetAllAsync(
        int? accountId, int? categoryId, TransactionType? type, DateOnly? from, DateOnly? to);

    Task<ServiceResult<TransactionResponse>> GetByIdAsync(int id);
    Task<ServiceResult<TransactionResponse>> CreateAsync(CreateTransactionRequest request);
    Task<ServiceResult<TransactionResponse>> UpdateAsync(int id, UpdateTransactionRequest request);
    Task<ServiceResult> DeleteAsync(int id);
    Task<ServiceResult<List<CategorySpendingResponse>>> GetMonthlySummaryAsync(int year, int month);
}