using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyProject.Data;
using MyProject.Models;
using MyProject.DTOs;
using MyProject.Services;
using Microsoft.AspNetCore.Authorization;

namespace MyProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountsController : BaseApiController
    {
        private readonly AppDbContext _context;

        public AccountsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Accounts
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Account>>> GetAccounts()
        {

            return await _context.Accounts
                .Where(a => a.UserId == UserId)
                .ToListAsync();
        }

        // GET: api/Accounts/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Account>> GetAccount(int id)
        {

            var account = await _context.Accounts
                .FirstOrDefaultAsync(a => a.Id == id && a.UserId == UserId);

            if (account == null)
                return NotFound();

            return account;
        }

        // POST: api/Accounts
        [HttpPost]
        public async Task<ActionResult<Account>> PostAccount(AccountDto dto)
        {
            var account = new Account
            {
                Name = dto.Name,
                Balance = dto.Balance,
                UserId = UserId
            };

            _context.Accounts.Add(account);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetAccount),
                new { id = account.Id },
                account
            );
        }

        // PUT: api/Accounts/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutAccount(int id, AccountDto dto)
        {

            var account = await _context.Accounts
                .FirstOrDefaultAsync(a => a.Id == id && a.UserId == UserId);

            if (account == null)
                return NotFound();

            account.Name = dto.Name;
            account.Balance = dto.Balance;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/Accounts/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAccount(int id)
        {

            var account = await _context.Accounts
                .FirstOrDefaultAsync(a => a.Id == id && a.UserId == UserId);

            if (account == null)
                return NotFound();

            _context.Accounts.Remove(account);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
    