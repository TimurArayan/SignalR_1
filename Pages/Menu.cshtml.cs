using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ChatAppRazorSignalR.Pages
{
    [Authorize]
    public class MenuModel : PageModel
    {
        public void OnGet()
        {
        }
    }
}
