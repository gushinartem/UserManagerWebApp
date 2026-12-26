using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using UserManager.Services;

namespace UserManager.Pages
{
    public class EmailVerificationModel : PageModel
    {
        public UserService _userService;

        public EmailVerificationModel(UserService userService)
        {
            _userService = userService;
        }

        [BindProperty(SupportsGet =true)]
        public string? UserId { get; set; }
        [BindProperty(SupportsGet =true)]
        public string? Token { get; set; }


        public bool Success { get; set; } = false;

        public async Task OnGet()
        {
            Success = await _userService.ConfirmEmailAsync(UserId, Token) ? true : false;
        }
    }
}
