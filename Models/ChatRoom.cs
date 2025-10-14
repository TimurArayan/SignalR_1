using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ChatAppRazorSignalR.Models
{
    public class ChatRoom
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = null!;

        public string CreatedByUserId { get; set; } = null!;
        public ApplicationUser CreatedByUser { get; set; } = null!;

        public ICollection<Message> Messages { get; set; } = new List<Message>();
    }
}
