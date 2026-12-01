using Microsoft.AspNetCore.Mvc;
using PersonalFinanceAPI.Dtos;
using PersonalFinanceAPI.Extensions;
using PersonalFinanceAPI.Services;

namespace PersonalFinanceAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AccountsController(IAccountService accountService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<AccountResponse>>> GetAll()
        => Ok(await accountService.GetAllAsync());

    [HttpGet("balances")]
    public async Task<ActionResult<List<AccountBalanceResponse>>> GetBalances()
        => Ok(await accountService.GetBalancesAsync());

    [HttpGet("{id:int}", Name = "GetAccountById")]
    public async Task<ActionResult<AccountResponse>> GetById(int id)
    {
        var result = await accountService.GetByIdAsync(id);
        return result.IsSuccess ? Ok(result.Value) : this.ToProblem(result);
    }

    [HttpPost]
    public async Task<ActionResult<AccountResponse>> Create(CreateAccountRequest request)
    {
        var result = await accountService.CreateAsync(request);

        if (!result.IsSuccess)
            return this.ToProblem(result);

        return CreatedAtRoute("GetAccountById", new { id = result.Value!.Id }, result.Value);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<AccountResponse>> Update(int id, UpdateAccountRequest request)
    {
        var result = await accountService.UpdateAsync(id, request);
        return result.IsSuccess ? Ok(result.Value) : this.ToProblem(result);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await accountService.DeleteAsync(id);
        return result.IsSuccess ? NoContent() : this.ToProblem(result);
    }
}