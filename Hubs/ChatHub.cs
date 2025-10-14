using ChatAppRazorSignalR.Data;
using ChatAppRazorSignalR.Models;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace ChatAppRazorSignalR.Hubs
{
    public class ChatHub : Hub
    {
        private readonly AppDbContext _context;

        public ChatHub(AppDbContext context)
        {
            _context = context;
        }

        public async Task JoinRoom(string roomName)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, roomName);
        }

        public async Task SendMessage(string roomName, string user, string message)
        {
            var room = await _context.ChatRooms.FirstOrDefaultAsync(r => r.Name == roomName);
            if (room == null) return;

            var msg = new Message
            {
                ChatRoomId = room.Id,
                UserName = user,
                Text = message,
                SentAt = DateTime.Now
            };

            _context.Messages.Add(msg);
            await _context.SaveChangesAsync();

            // Отправляем ID, имя, текст и creatorId комнаты
            await Clients.Group(roomName).SendAsync("ReceiveMessage", msg.Id, user, message, room.CreatedByUserId);
        }

        public async Task DeleteMessage(int messageId)
        {
            var userId = Context.User?.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return;

            var message = await _context.Messages
                .Include(m => m.ChatRoom)
                .FirstOrDefaultAsync(m => m.Id == messageId);

            if (message == null) return;

            var isAdmin = await _context.UserRoles
                .Join(_context.Roles, ur => ur.RoleId, r => r.Id, (ur, r) => new { ur, r })
                .Where(x => x.ur.UserId == userId && x.r.Name == "Admin")
                .AnyAsync();

            var isModerator = await _context.UserRoles
                .Join(_context.Roles, ur => ur.RoleId, r => r.Id, (ur, r) => new { ur, r })
                .Where(x => x.ur.UserId == userId && x.r.Name == "Moderator")
                .AnyAsync();

            if (isAdmin || (isModerator && message.ChatRoom.CreatedByUserId == userId))
            {
                _context.Messages.Remove(message);
                await _context.SaveChangesAsync();
                await Clients.Group(message.ChatRoom.Name).SendAsync("DeleteMessage", messageId);
            }
        }
    }
}
