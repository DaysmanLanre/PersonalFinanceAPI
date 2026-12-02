using Microsoft.EntityFrameworkCore;
using PersonalFinanceAPI.Common;
using PersonalFinanceAPI.DataAccess;
using PersonalFinanceAPI.Dtos;
using PersonalFinanceAPI.Entities;

namespace PersonalFinanceAPI.Services;

public class TransactionService(FinanceDbContext dbContext) : ITransactionService
{
    public async Task<List<TransactionResponse>> GetAllAsync(
        int? accountId, int? categoryId, TransactionType? type, DateOnly? from, DateOnly? to)
    {
        var query = dbContext.Transactions.AsQueryable();

        if (accountId is not null)
            query = query.Where(transaction => transaction.AccountId == accountId);

        if (categoryId is not null)
            query = query.Where(transaction => transaction.CategoryId == categoryId);

        if (type is not null)
            query = query.Where(transaction => transaction.Type == type);

        if (from is not null)
            query = query.Where(transaction => transaction.Date >= from);

        if (to is not null)
            query = query.Where(transaction => transaction.Date <= to);

        return await query
            .OrderByDescending(transaction => transaction.Date)
            .Select(transaction => new TransactionResponse
            {
                Id = transaction.Id,
                Description = transaction.Description,
                Amount = transaction.Amount,
                Type = transaction.Type,
                Date = transaction.Date,
                AccountId = transaction.AccountId,
                AccountName = transaction.Account!.Name,
                CategoryId = transaction.CategoryId,
                CategoryName = transaction.Category!.Name
            })
            .ToListAsync();
    }

    public async Task<ServiceResult<TransactionResponse>> GetByIdAsync(int id)
    {
        var transaction = await dbContext.Transactions
            .Include(t => t.Account)
            .Include(t => t.Category)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (transaction is null)
            return ServiceResult<TransactionResponse>.Fail(
                ServiceError.NotFound, $"A transaction with ID {id} was not found.");

        return ServiceResult<TransactionResponse>.Success(ToResponse(transaction));
    }

    public async Task<ServiceResult<TransactionResponse>> CreateAsync(CreateTransactionRequest request)
    {
        var error = await ValidateAsync(
            request.Description, request.Amount, request.AccountId, request.CategoryId);

        if (error is not null)
            return ServiceResult<TransactionResponse>.Fail(error.Value.Error, error.Value.Message);

        var transaction = new Transaction
        {
            Description = request.Description,
            Amount = request.Amount,
            Type = request.Type,
            Date = request.Date,
            AccountId = request.AccountId,
            CategoryId = request.CategoryId
        };

        dbContext.Transactions.Add(transaction);
        await dbContext.SaveChangesAsync();

        await dbContext.Entry(transaction).Reference(t => t.Account).LoadAsync();
        await dbContext.Entry(transaction).Reference(t => t.Category).LoadAsync();

        return ServiceResult<TransactionResponse>.Success(ToResponse(transaction));
    }

    public async Task<ServiceResult<TransactionResponse>> UpdateAsync(int id, UpdateTransactionRequest request)
    {
        var transaction = await dbContext.Transactions.FindAsync(id);

        if (transaction is null)
            return ServiceResult<TransactionResponse>.Fail(
                ServiceError.NotFound, $"A transaction with ID {id} was not found.");

        var error = await ValidateAsync(
            request.Description, request.Amount, request.AccountId, request.CategoryId);

        if (error is not null)
            return ServiceResult<TransactionResponse>.Fail(error.Value.Error, error.Value.Message);

        transaction.Description = request.Description;
        transaction.Amount = request.Amount;
        transaction.Type = request.Type;
        transaction.Date = request.Date;
        transaction.AccountId = request.AccountId;
        transaction.CategoryId = request.CategoryId;

        await dbContext.SaveChangesAsync();

        await dbContext.Entry(transaction).Reference(t => t.Account).LoadAsync();
        await dbContext.Entry(transaction).Reference(t => t.Category).LoadAsync();

        return ServiceResult<TransactionResponse>.Success(ToResponse(transaction));
    }

    public async Task<ServiceResult> DeleteAsync(int id)
    {
        var transaction = await dbContext.Transactions.FindAsync(id);

        if (transaction is null)
            return ServiceResult.Fail(
                ServiceError.NotFound, $"A transaction with ID {id} was not found.");

        dbContext.Transactions.Remove(transaction);
        await dbContext.SaveChangesAsync();

        return ServiceResult.Success();
    }

    public async Task<ServiceResult<List<CategorySpendingResponse>>> GetMonthlySummaryAsync(int year, int month)
    {
        if (year < 1 || year > 9999 || month < 1 || month > 12)
            return ServiceResult<List<CategorySpendingResponse>>.Fail(
                ServiceError.Validation, "Year must be 1-9999 and month must be 1-12.");

        var start = new DateOnly(year, month, 1);
        var end = start.AddMonths(1);

        var summary = await dbContext.Transactions
            .Where(t => t.Type == TransactionType.Expense && t.Date >= start && t.Date < end)
            .GroupBy(t => new { t.CategoryId, t.Category!.Name })
            .Select(group => new CategorySpendingResponse
            {
                CategoryId = group.Key.CategoryId,
                CategoryName = group.Key.Name,
                TotalSpent = group.Sum(t => t.Amount)
            })
            .OrderByDescending(item => item.TotalSpent)
            .ToListAsync();

        return ServiceResult<List<CategorySpendingResponse>>.Success(summary);
    }

    private async Task<(ServiceError Error, string Message)?> ValidateAsync(
        string description, decimal amount, int accountId, int categoryId)
    {
        if (string.IsNullOrWhiteSpace(description))
            return (ServiceError.Validation, "Description cannot be empty.");

        if (amount <= 0)
            return (ServiceError.Validation, "Amount must be greater than 0.");

        if (!await dbContext.Accounts.AnyAsync(account => account.Id == accountId))
            return (ServiceError.Validation, $"Account with ID {accountId} does not exist.");

        if (!await dbContext.Categories.AnyAsync(category => category.Id == categoryId))
            return (ServiceError.Validation, $"Category with ID {categoryId} does not exist.");

        return null;
    }

    private static TransactionResponse ToResponse(Transaction transaction) => new()
    {
        Id = transaction.Id,
        Description = transaction.Description,
        Amount = transaction.Amount,
        Type = transaction.Type,
        Date = transaction.Date,
        AccountId = transaction.AccountId,
        AccountName = transaction.Account!.Name,
        CategoryId = transaction.CategoryId,
        CategoryName = transaction.Category!.Name
    };
}