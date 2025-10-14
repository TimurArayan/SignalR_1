using ChatAppRazorSignalR.Data;
using ChatAppRazorSignalR.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace ChatAppRazorSignalR.Pages.Chat
{
    [Authorize]
    public class RoomModel : PageModel
    {
        private readonly AppDbContext _context;

        public RoomModel(AppDbContext context)
        {
            _context = context;
        }

        public int RoomId { get; set; }
        public string RoomName { get; set; } = string.Empty;
        public List<Message> Messages { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(int roomId)
        {
            var room = await _context.ChatRooms
                .Include(r => r.Messages)
                .FirstOrDefaultAsync(r => r.Id == roomId);

            if (room == null)
                return NotFound();

            RoomId = room.Id;
            RoomName = room.Name;
            Messages = room.Messages.OrderBy(m => m.SentAt).ToList();

            return Page();
        }
    }
}
