using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyProject.Data;
using MyProject.Models;
using MyProject.DTOs;
using MyProject.DTO_Response;

namespace MyProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ExpensesController : BaseApiController
    {
        public ExpensesController(AppDbContext context) : base(context) { }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ExpenseResponseDto>>> GetExpenses()
        {
            var expenses = await _context.Expenses
                .Where(e => e.UserId == UserId)
                .Include(e => e.Category)
                .Include(e => e.Account)
                .OrderByDescending(e => e.DateIncurred)
                .Select(e => new ExpenseResponseDto
                {
                    Id = e.Id,
                    Description = e.Description,
                    Amount = e.Amount,
                    DateIncurred = e.DateIncurred,
                    CategoryName = e.Category!.Name,
                    AccountName = e.Account!.Name
                })
                .ToListAsync();

            return Ok(expenses);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ExpenseResponseDto>> GetExpense(int id)
        {

            var expense = await _context.Expenses
                .Include(e => e.Category)
                .Include(e => e.Account)
                .Where(e => e.Id == id && e.UserId == UserId)
                .Select(e => new ExpenseResponseDto
                {
                    Id = e.Id,
                    Description = e.Description,
                    Amount = e.Amount,
                    DateIncurred = e.DateIncurred,
                    CategoryName = e.Category!.Name,
                    AccountName = e.Account!.Name
                })
                .FirstOrDefaultAsync();

            if (expense == null)
                return NotFound();

            return Ok(expense);
        }

  
        [HttpPost]
        public async Task<ActionResult<ExpenseResponseDto>> PostExpense(ExpensesDto dto)
        {
            if (dto.CategoryId == null)
                dto.CategoryId = await GetDefaultCategoryIdAsync("Expenses","Other");

            if (dto.AccountId == null)
                dto.AccountId = await GetDefaultAccountIdAsync();

            bool categoryExists = await _context.Categories
                .AnyAsync(c => c.Id == dto.CategoryId && c.UserId == UserId);

            bool accountExists = await _context.Accounts
                .AnyAsync(a => a.Id == dto.AccountId && a.UserId == UserId);

            if (!categoryExists || !accountExists)
                return BadRequest("Invalid category or account.");

            var expense = new Expenses
            {
                Description = dto.Description,
                Amount = dto.Amount,
                DateIncurred = DateOnly.FromDateTime(dto.DateIncurred ?? DateTime.Now),
                CategoryId = dto.CategoryId,
                AccountId = dto.AccountId,
                UserId = UserId
            };

            _context.Expenses.Add(expense);
            await _context.SaveChangesAsync();

            var createdExpense = await _context.Expenses
                .Include(e => e.Category)
                .Include(e => e.Account)
                .Where(e => e.Id == expense.Id)
                .Select(e => new ExpenseResponseDto
                {
                    Id = e.Id,
                    Description = e.Description,
                    Amount = e.Amount,
                    DateIncurred = e.DateIncurred,
                    CategoryName = e.Category!.Name,
                    AccountName = e.Account!.Name
                })
                .FirstAsync();

            return CreatedAtAction(
                nameof(GetExpense),
                new { id = createdExpense.Id },
                createdExpense
            );
        }

        // PUT: api/Expenses/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutExpense(int id, ExpensesDto dto)
        {

            var expense = await _context.Expenses
                .FirstOrDefaultAsync(e => e.Id == id && e.UserId == UserId);

            if (expense == null)
                return NotFound();

            expense.Description = dto.Description;
            expense.Amount = dto.Amount;
            expense.DateIncurred = DateOnly.FromDateTime(dto.DateIncurred ?? DateTime.Now);
            expense.CategoryId = dto.CategoryId;
            expense.AccountId = dto.AccountId;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE: api/Expenses/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteExpense(int id)
        {

            var expense = await _context.Expenses
                .FirstOrDefaultAsync(e => e.Id == id && e.UserId == UserId);

            if (expense == null)
                return NotFound();

            _context.Expenses.Remove(expense);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}

