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
    public class IncomesController : BaseApiController
    {
        public IncomesController(AppDbContext context) : base(context) { }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<IncomeResponseDto>>> GetIncomes()
        {

            var incomes = await _context.Income
                .Where(i => i.UserId == UserId)
                .Include(i => i.Category)
                .Include(i => i.Account)
                .OrderByDescending(i => i.DateReceived)
                .Select(i => new IncomeResponseDto
                {
                    Id = i.Id,
                    Source = i.Source,
                    Amount = i.Amount,
                    DateReceived = i.DateReceived,
                    CategoryName = i.Category!.Name,
                    AccountName = i.Account!.Name
                })
                .ToListAsync();

            return Ok(incomes);
        }

        // GET: api/Incomes/5
        [HttpGet("{id}")]
        public async Task<ActionResult<IncomeResponseDto>> GetIncome(int id)
        {

            var income = await _context.Income
                .Include(i => i.Category)
                .Include(i => i.Account)
                .Where(i => i.Id == id && i.UserId == UserId)
                .Select(i => new IncomeResponseDto
                {
                    Id = i.Id,
                    Source = i.Source,
                    Amount = i.Amount,
                    DateReceived = i.DateReceived,
                    CategoryName = i.Category!.Name,
                    AccountName = i.Account!.Name
                })
                .FirstOrDefaultAsync();

            if (income == null)
                return NotFound();

            return Ok(income);
        }

        // POST: api/Incomes
        [HttpPost]
        public async Task<ActionResult<IncomeResponseDto>> PostIncome(IncomeDto dto)
        {

            if (dto.CategoryId == null)
                dto.CategoryId = await GetDefaultCategoryIdAsync("Income", "Salary");

            if (dto.AccountId == null)
                dto.AccountId = await GetDefaultAccountIdAsync();

            bool categoryExists = await _context.Categories
                .AnyAsync(c => c.Id == dto.CategoryId && c.UserId == UserId && c.Type == "Income");

            bool accountExists = await _context.Accounts
                .AnyAsync(a => a.Id == dto.AccountId && a.UserId == UserId);

            if (!categoryExists || !accountExists)
                return BadRequest("Invalid category or account.");
                
            var income = new Income
            {
                Source = dto.Source,
                Amount = dto.Amount,
                DateReceived = dto.DateReceived ?? DateOnly.FromDateTime(DateTime.Now),
                CategoryId = dto.CategoryId,
                AccountId = dto.AccountId,
                UserId = UserId
            };

            _context.Income.Add(income);
            await _context.SaveChangesAsync();

            var createdIncome = await _context.Income
                .Include(i => i.Category)
                .Include(i => i.Account)
                .Where(i => i.Id == income.Id)
                .Select(i => new IncomeResponseDto
                {
                    Id = i.Id,
                    Source = i.Source,
                    Amount = i.Amount,
                    DateReceived = i.DateReceived,
                    CategoryName = i.Category!.Name,
                    AccountName = i.Account!.Name
                })
                .FirstAsync();

            return CreatedAtAction(
                nameof(GetIncome),
                new { id = createdIncome.Id },
                createdIncome
            );  
        }

        // PUT: api/Incomes/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutIncome(int id, IncomeDto dto)
        {

            var income = await _context.Income
                .FirstOrDefaultAsync(i => i.Id == id && i.UserId == UserId);

            if (income == null)
                return NotFound();

            income.Source = dto.Source;
            income.Amount = dto.Amount;
            income.DateReceived = dto.DateReceived ?? DateOnly.FromDateTime(DateTime.Now);
            income.CategoryId = dto.CategoryId;
            income.AccountId = dto.AccountId;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE: api/Incomes/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteIncome(int id)
        {

            var income = await _context.Income
                .FirstOrDefaultAsync(i => i.Id == id && i.UserId == UserId);

            if (income == null)
                return NotFound();

            _context.Income.Remove(income);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}

