using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authorization;

namespace ChatAppRazorSignalR.Pages
{
    public class IndexModel : PageModel
    {
        public IActionResult OnGet()
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                // Если пользователь уже вошёл — отправляем его в чат
                return RedirectToPage("/Chat/Index");
            }

            // Если нет — просто показываем страницу
            return Page();
        }
    }
}
