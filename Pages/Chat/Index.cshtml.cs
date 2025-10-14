using ChatAppRazorSignalR.Data;
using ChatAppRazorSignalR.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace ChatAppRazorSignalR.Pages.Chat
{
    [Authorize]
    public class IndexModel : PageModel
    {
        private readonly AppDbContext _context;

        public IndexModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public string RoomName { get; set; } = string.Empty;

        public string? ErrorMessage { get; set; }
        public string? SuccessMessage { get; set; }

        public async Task<IActionResult> OnPostAsync()
        {
            if (string.IsNullOrWhiteSpace(RoomName))
            {
                ErrorMessage = "Введите название комнаты.";
                return Page();
            }

            var room = await _context.ChatRooms
                .FirstOrDefaultAsync(r => r.Name == RoomName);

            if (room == null)
            {
                ErrorMessage = "Такого чата не существует.";
                return Page();
            }

            // если комната существует — перенаправляем в чат
            return RedirectToPage("/Chat/Room", new { roomId = room.Id });
        }
    }
}
