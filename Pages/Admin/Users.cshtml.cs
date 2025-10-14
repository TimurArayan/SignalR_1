using ChatAppRazorSignalR.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ChatAppRazorSignalR.Pages.Admin
{
    [Authorize(Roles = "Admin")]
    public class UsersModel : PageModel
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public UsersModel(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        public List<(ApplicationUser User, IList<string> Roles)> Users { get; set; } = new();

        public async Task OnGetAsync()
        {
            var allUsers = _userManager.Users.ToList();
            foreach (var user in allUsers)
            {
                if (user.Email == "admin@chat.com") continue; // не показываем админа
                var roles = await _userManager.GetRolesAsync(user);
                Users.Add((user, roles));
            }
        }

        public async Task<IActionResult> OnPostMakeModeratorAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user != null)
                await _userManager.AddToRoleAsync(user, "Moderator");

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostRemoveModeratorAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user != null)
                await _userManager.RemoveFromRoleAsync(user, "Moderator");

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostDeleteUserAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user != null)
                await _userManager.DeleteAsync(user);

            return RedirectToPage();
        }
    }
}
