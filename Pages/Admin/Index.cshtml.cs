using ChatAppRazorSignalR.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ChatAppRazorSignalR.Pages.Admin
{
    [Authorize(Roles = "Admin")]
    public class IndexModel : PageModel
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public IndexModel(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }

        public List<(ApplicationUser User, IList<string> Roles)> Users { get; set; } = new();

        public async Task OnGetAsync()
        {
            var allUsers = _userManager.Users.ToList();
            foreach (var user in allUsers)
            {
                var roles = await _userManager.GetRolesAsync(user);
                Users.Add((user, roles));
            }
        }

        public async Task<IActionResult> OnPostMakeModeratorAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user != null && !await _userManager.IsInRoleAsync(user, "Moderator"))
                await _userManager.AddToRoleAsync(user, "Moderator");

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostRemoveModeratorAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user != null && await _userManager.IsInRoleAsync(user, "Moderator"))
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
