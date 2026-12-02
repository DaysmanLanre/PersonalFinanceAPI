using Microsoft.AspNetCore.Mvc;
using PersonalFinanceAPI.Dtos;
using PersonalFinanceAPI.Entities;
using PersonalFinanceAPI.Extensions;
using PersonalFinanceAPI.Services;

namespace PersonalFinanceAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TransactionsController(ITransactionService transactionService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<TransactionResponse>>> GetAll(
        int? accountId,
        int? categoryId,
        TransactionType? type,
        DateOnly? from,
        DateOnly? to)
        => Ok(await transactionService.GetAllAsync(accountId, categoryId, type, from, to));

    [HttpGet("summary")]
    public async Task<ActionResult<List<CategorySpendingResponse>>> GetMonthlySummary(int year, int month)
    {
        var result = await transactionService.GetMonthlySummaryAsync(year, month);
        return result.IsSuccess ? Ok(result.Value) : this.ToProblem(result);
    }

    [HttpGet("{id:int}", Name = "GetTransactionById")]
    public async Task<ActionResult<TransactionResponse>> GetById(int id)
    {
        var result = await transactionService.GetByIdAsync(id);
        return result.IsSuccess ? Ok(result.Value) : this.ToProblem(result);
    }

    [HttpPost]
    public async Task<ActionResult<TransactionResponse>> Create(CreateTransactionRequest request)
    {
        var result = await transactionService.CreateAsync(request);

        if (!result.IsSuccess)
            return this.ToProblem(result);

        return CreatedAtRoute("GetTransactionById", new { id = result.Value!.Id }, result.Value);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<TransactionResponse>> Update(int id, UpdateTransactionRequest request)
    {
        var result = await transactionService.UpdateAsync(id, request);
        return result.IsSuccess ? Ok(result.Value) : this.ToProblem(result);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await transactionService.DeleteAsync(id);
        return result.IsSuccess ? NoContent() : this.ToProblem(result);
    }
}