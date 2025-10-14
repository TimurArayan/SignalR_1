using ChatAppRazorSignalR.Data;
using ChatAppRazorSignalR.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace ChatAppRazorSignalR.Pages.Admin
{
    [Authorize(Roles = "Admin")]
    public class ChatsModel : PageModel
    {
        private readonly AppDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public ChatsModel(AppDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public List<ChatRoom> Chats { get; set; } = new();

        public async Task OnGetAsync()
        {
            Chats = await _context.ChatRooms
                .Include(c => c.CreatedByUser)
                .ToListAsync();
        }

        public async Task<IActionResult> OnPostCreateChatAsync(string chatName)
        {
            if (string.IsNullOrWhiteSpace(chatName))
            {
                ModelState.AddModelError(string.Empty, "Название чата не может быть пустым.");
                return Page();
            }

            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                ModelState.AddModelError(string.Empty, "Ошибка: не удалось определить текущего пользователя.");
                return Page();
            }

            var chatRoom = new ChatRoom
            {
                Name = chatName.Trim(),
                CreatedByUserId = user.Id // ✅ Ключевое поле
            };

            _context.ChatRooms.Add(chatRoom);
            await _context.SaveChangesAsync();

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostDeleteChatAsync(int id)
        {
            var chat = await _context.ChatRooms.FindAsync(id);
            if (chat != null)
            {
                _context.ChatRooms.Remove(chat);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage();
        }
    }
}
