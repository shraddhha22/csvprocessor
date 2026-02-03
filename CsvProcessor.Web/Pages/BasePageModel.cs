using System.Security.Claims;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CsvProcessor.Web.Pages
{
    public class BasePageModel : PageModel
    {
        protected int? CurrentUserId
        {
            get
            {
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
                if (userIdClaim != null && int.TryParse(userIdClaim.Value, out int userId))
                {
                    return userId;
                }
                return null;
            }
        }

        protected string? CurrentUserEmail => User.FindFirst(ClaimTypes.Email)?.Value;

        protected bool IsAuthenticated => User.Identity?.IsAuthenticated ?? false;
    }
}
