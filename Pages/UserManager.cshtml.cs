using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Diagnostics;
using UserManager.Services;

namespace UserManager.Pages
{
    [Authorize]
    public class UserManagerModel : PageModel
    {

        private UserService _userService;

        public UserManagerModel(UserService userService) 
        {
            _userService = userService;
        }

        public void OnGet()
        {
        }


        public async Task<IActionResult> OnPostLogout()
        {
            _userService.LogoutAsync();
            return RedirectToPage("/login");
        }
    }

}
