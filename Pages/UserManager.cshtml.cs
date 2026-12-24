using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Diagnostics;
using System.Linq.Expressions;
using UserManager.Services;

namespace UserManager.Pages
{
    [Authorize]
    public class UserManagerModel : PageModel
    {

        private UserService _userService;

        public int randomInt { get; set; }

        public UserManagerModel(UserService userService) 
        {
            _userService = userService;
        }

        public void OnGet()
        {
            randomInt = Random.Shared.Next(1, 100);
        }


        public void OnPostBlock()
        {
            
        }


        public async Task<IActionResult> OnPostLogout()
        {
            try
            {
                _userService.LogoutAsync();
            }
            
            catch{

            }
            return RedirectToPage("/login");
        }
    }

}
