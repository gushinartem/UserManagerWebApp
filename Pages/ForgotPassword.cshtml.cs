using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using UserManager.Enums;
using UserManager.Services;

namespace UserManager.Pages
{
    public class ForgotPasswordModel : PageModel
    {

        public UserService _userService { get; set; }

        public ForgotPasswordModel(UserService userService)
        {
            _userService = userService;
        }

        [BindProperty]
        [EmailAddress]
        [Required]
        [MaxLength(256)]
        public string Email { get; set; }
        public IActionResult OnGet()
        {
            if (_userService.IsLoggedIn(User))
            {
                return RedirectToPage("/usermanager");
            }
            return Page();
        }


        public async Task<IActionResult> OnPost()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }
            try
            {
                var data = await _userService.GetResetPasswordTokenAsync(Email);
                if (data is null)
                {
                    ModelState.AddModelError(string.Empty, "This email is not reigstered");
                    return Page();
                }
                return RedirectToPage("/ResetPassword", new { userId = data.Value.userId, token = data.Value.token });
            }
            catch (Exception)
            {
                TempData["Status"] = (int)StatusMessageEnum.SomethingWentWrong;
                return RedirectToPage("/Login");
            }
        }
    }
}
