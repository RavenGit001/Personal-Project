using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyProject.Data;
using System.Security.Claims;

namespace MyProject.Controllers
{
    [Authorize]
    public abstract class BaseApiController : ControllerBase
    {
        protected readonly AppDbContext _context;

        public BaseApiController(AppDbContext context)
        {
            _context = context;
        }



        protected int UserId
        {
            get
            {
                // Look for the custom "UserId" claim
                var userIdClaim = User.FindFirst("UserId");

                if (userIdClaim == null)
                    throw new UnauthorizedAccessException("UserId claim missing.");

                if (!int.TryParse(userIdClaim.Value, out int userId))
                    throw new UnauthorizedAccessException("UserId claim is not a valid integer.");

                return userId;
            }
        }

        protected async Task<int> GetDefaultCategoryIdAsync(string type = "Expenses", string defaultName = "other" )
        {
            var category = await _context.Categories
        .FirstOrDefaultAsync(c => c.UserId == UserId && c.Type == type && c.Name == defaultName);

            if (category == null)
                category = await _context.Categories
                    .Where(c => c.UserId == UserId && c.Type == type)
                    .FirstOrDefaultAsync();

            if (category == null)
                throw new Exception($"No {type} category found for this user.");

            return category.Id;
        }

        protected async Task<int> GetDefaultAccountIdAsync()
        {
            var account = await _context.Accounts
                .FirstOrDefaultAsync(a => a.UserId == UserId && a.Name == "Cash");

            if (account == null)
                account = await _context.Accounts
                    .Where(a => a.UserId == UserId)
                    .FirstOrDefaultAsync();

            if (account == null)
                throw new Exception("No account found for this user.");

            return account.Id;
        }


    }
}
