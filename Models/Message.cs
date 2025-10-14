using System;
using System.ComponentModel.DataAnnotations;

namespace ChatAppRazorSignalR.Models
{
    public class Message
    {
        public int Id { get; set; }

        public int ChatRoomId { get; set; }
        public ChatRoom ChatRoom { get; set; } = null!;

        [Required]
        public string UserName { get; set; } = null!;

        [Required]
        public string Text { get; set; } = null!;

        public DateTime SentAt { get; set; }
    }
}
