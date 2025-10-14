using ChatAppRazorSignalR.Data;
using ChatAppRazorSignalR.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Identity;
using System.Threading.Tasks;

namespace ChatAppRazorSignalR.Pages.Chat
{
    [Authorize(Roles = "Admin,Moderator")]
    public class CreateModel : PageModel
    {
        private readonly AppDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public CreateModel(AppDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [BindProperty]
        public ChatRoom ChatRoom { get; set; } = null!; // убрали warning

        public async Task<IActionResult> OnPostAsync()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                ModelState.AddModelError(string.Empty, "Ошибка: пользователь не найден. Войдите в систему.");
                return Page();
            }

            ChatRoom.CreatedByUserId = user.Id;
            _context.ChatRooms.Add(ChatRoom);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }

    }
}
