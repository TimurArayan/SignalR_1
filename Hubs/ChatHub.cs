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

        public async Task JoinRoom(string roomName, string userName)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, roomName);
            await Clients.Group(roomName).SendAsync("SystemMessage", $"Пользователь {userName} вошёл в комнату");
        }

        public async Task LeaveRoom(string roomName, string userName)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, roomName);
            await Clients.Group(roomName).SendAsync("SystemMessage", $"Пользователь {userName} покинул комнату");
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

            var authorId = Context.User?.FindFirstValue(ClaimTypes.NameIdentifier);
            var isAuthorAdmin = await _context.UserRoles
                .Join(_context.Roles, ur => ur.RoleId, r => r.Id, (ur, r) => new { ur, r })
                .Where(x => x.ur.UserId == authorId && x.r.Name == "Admin")
                .AnyAsync();

            string authorRole = isAuthorAdmin ? "Admin" : "User";

            await Clients.Group(roomName).SendAsync("ReceiveMessage", msg.Id, user, message, room.CreatedByUserId, authorRole);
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

            var messageUser = await _context.Users
                .FirstOrDefaultAsync(u => u.UserName == message.UserName);

            var isMessageFromAdmin = messageUser != null &&
                                     await _context.UserRoles
                                         .Join(_context.Roles, ur => ur.RoleId, r => r.Id, (ur, r) => new { ur, r })
                                         .Where(x => x.ur.UserId == messageUser.Id && x.r.Name == "Admin")
                                         .AnyAsync();

            if (isAdmin ||
                (message.UserName == Context.User?.Identity?.Name) ||
                (isModerator && message.ChatRoom.CreatedByUserId == userId && !isMessageFromAdmin))
            {
                _context.Messages.Remove(message);
                await _context.SaveChangesAsync();
                await Clients.Group(message.ChatRoom.Name).SendAsync("DeleteMessage", messageId);
            }
        }
    }
}
