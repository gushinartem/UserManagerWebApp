using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;
using System.ComponentModel.DataAnnotations;
using System.Data.Common;
using UserManager.Enums;
using UserManager.Services;

namespace UserManager.Pages
{
    public class LoginModel : PageModel
    {

        private UserService _userService { get; set; }

        public LoginModel(UserService userService)
        {
            _userService = userService;
        }


        [BindProperty]
        public InputModel Input { get; set; } = null!;

        public IActionResult OnGet()
        {
            if(_userService.IsLoggedIn(User))
            {
                return RedirectToPage("/usermanager");
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            try
            {
                string? error = await _userService.LogInAsync(Input.Email, Input.Password, Input.RememberMe);
                if (error is null)
                {
                    return RedirectToPage("/usermanager");
                }
                ModelState.AddModelError(string.Empty, error);
                return Page();
            }
            catch (Exception ex) when (ex is DbException or DbUpdateException)
            {
                Console.WriteLine("exception");
                TempData["Status"] = (int)StatusMessageEnum.SomethingWentWrong;
                return Page();
            }
            
        }




        public class InputModel
        {
            [EmailAddress]
            [Required(ErrorMessage = "Enter email address")]
            public required string Email { get; set; }

            [Required(ErrorMessage = "Enter the password")]
            [DataType(DataType.Password)]
            public required string Password { get; set; }

            public bool RememberMe { get; set; } = false;
        }
    }


    
}
