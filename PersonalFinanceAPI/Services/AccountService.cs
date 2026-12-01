using Microsoft.EntityFrameworkCore;
using PersonalFinanceAPI.Common;
using PersonalFinanceAPI.DataAccess;
using PersonalFinanceAPI.Dtos;
using PersonalFinanceAPI.Entities;

namespace PersonalFinanceAPI.Services;

public class AccountService(FinanceDbContext dbContext) : IAccountService
{
    public async Task<List<AccountResponse>> GetAllAsync()
    {
        return await dbContext.Accounts
            .Select(account => new AccountResponse
            {
                Id = account.Id,
                Name = account.Name,
                OpeningBalance = account.OpeningBalance
            })
            .ToListAsync();
    }

    public async Task<ServiceResult<AccountResponse>> GetByIdAsync(int id)
    {
        var account = await dbContext.Accounts.FindAsync(id);

        if (account is null)
            return ServiceResult<AccountResponse>.Fail(
                ServiceError.NotFound, $"An account with ID {id} was not found.");

        return ServiceResult<AccountResponse>.Success(ToResponse(account));
    }

    public async Task<ServiceResult<AccountResponse>> CreateAsync(CreateAccountRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            return ServiceResult<AccountResponse>.Fail(
                ServiceError.Validation, "Account name cannot be empty.");

        var account = new Account
        {
            Name = request.Name,
            OpeningBalance = request.OpeningBalance
        };

        dbContext.Accounts.Add(account);
        await dbContext.SaveChangesAsync();

        return ServiceResult<AccountResponse>.Success(ToResponse(account));
    }

    public async Task<ServiceResult<AccountResponse>> UpdateAsync(int id, UpdateAccountRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            return ServiceResult<AccountResponse>.Fail(
                ServiceError.Validation, "Account name cannot be empty.");

        var account = await dbContext.Accounts.FindAsync(id);

        if (account is null)
            return ServiceResult<AccountResponse>.Fail(
                ServiceError.NotFound, $"An account with ID {id} was not found.");

        account.Name = request.Name;
        account.OpeningBalance = request.OpeningBalance;
        await dbContext.SaveChangesAsync();

        return ServiceResult<AccountResponse>.Success(ToResponse(account));
    }

    public async Task<ServiceResult> DeleteAsync(int id)
    {
        var account = await dbContext.Accounts.FindAsync(id);

        if (account is null)
            return ServiceResult.Fail(
                ServiceError.NotFound, $"An account with ID {id} was not found.");

        var hasTransactions = await dbContext.Transactions
            .AnyAsync(transaction => transaction.AccountId == id);

        if (hasTransactions)
            return ServiceResult.Fail(
                ServiceError.Conflict, "This account has transactions and cannot be deleted.");

        dbContext.Accounts.Remove(account);
        await dbContext.SaveChangesAsync();

        return ServiceResult.Success();
    }

    public async Task<List<AccountBalanceResponse>> GetBalancesAsync()
    {
        return await dbContext.Accounts
            .Select(account => new AccountBalanceResponse
            {
                AccountId = account.Id,
                AccountName = account.Name,
                OpeningBalance = account.OpeningBalance,
                TotalIncome = account.Transactions
                    .Where(t => t.Type == TransactionType.Income)
                    .Sum(t => (decimal?)t.Amount) ?? 0,
                TotalExpenses = account.Transactions
                    .Where(t => t.Type == TransactionType.Expense)
                    .Sum(t => (decimal?)t.Amount) ?? 0
            })
            .ToListAsync();
    }

    private static AccountResponse ToResponse(Account account) => new()
    {
        Id = account.Id,
        Name = account.Name,    
        OpeningBalance = account.OpeningBalance
    };
}