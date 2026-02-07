using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace MyProject.Controllers
{
    [Authorize]
    public abstract class BaseApiController : ControllerBase
    {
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

    }
}
