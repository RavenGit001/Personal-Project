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
using Microsoft.AspNetCore.Authorization;

namespace MyProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class IncomesController : BaseApiController
    {
        private readonly AppDbContext _context;

        public IncomesController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Incomes
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Income>>> GetIncomes()
        {

            var incomes = await _context.Income
                .Where(i => i.UserId == UserId)
                .Include(i => i.Category)
                .Include(i => i.Account)
                .OrderByDescending(i => i.DateReceived)
                .ToListAsync();

            return Ok(incomes);
        }

        // GET: api/Incomes/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Income>> GetIncome(int id)
        {

            var income = await _context.Income
                .Include(i => i.Category)
                .Include(i => i.Account)
                .FirstOrDefaultAsync(i => i.Id == id && i.UserId == UserId);

            if (income == null)
                return NotFound();

            return Ok(income);
        }

        // POST: api/Incomes
        [HttpPost]
        public async Task<ActionResult<Income>> PostIncome(IncomeDto dto)
        {

            // Validate foreign keys (user-scoped)
            bool categoryExists = await _context.Categories
                .AnyAsync(c => c.Id == dto.CategoryId && c.UserId == UserId);

            bool accountExists = await _context.Accounts
                .AnyAsync(a => a.Id == dto.AccountId && a.UserId == UserId);

            var category = await _context.Categories
                .FirstOrDefaultAsync(c => c.Id == dto.CategoryId && c.UserId == UserId);

            if (category == null)
                return BadRequest("Invalid category.");

            // Check if the category is actually an Income type
            if (category.Type != "Income")
                return BadRequest("Selected category is not an Income category.");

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
            .Include(e => e.Category)
            .Include(e => e.Account)
            .FirstAsync(e => e.Id == income.Id);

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

