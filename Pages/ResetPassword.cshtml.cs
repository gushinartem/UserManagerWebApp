using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using UserManager.Enums;
using UserManager.Services;

namespace UserManager.Pages
{
    public class ResetPasswordModel : PageModel
    {

        public UserService _userService;
        public ResetPasswordModel(UserService userService) 
        {
            _userService = userService;
        }



        [BindProperty]
        [DataType(DataType.Password)]
        [MaxLength(256)]
        public string Password { get; set; }
        [BindProperty]
        [DataType(DataType.Password)]
        [MaxLength(256)]
        [Compare(nameof(Password), ErrorMessage = "Passwords do not match.")]
        [Display(Name = "Confirm password")]
        public string ConfirmPassword { get; set; }

        [BindProperty(SupportsGet = true)]
        public string UserId { get; set; }
        [BindProperty(SupportsGet = true)]
        public string Token { get; set; }
        
        public void OnGet()
        {

        }


        public async Task<IActionResult> OnPost()
        {
            try
            {
                await _userService.ResetPasswordAsync(UserId, Token, Password);
                TempData["Status"] = (int)StatusMessageEnum.SuccessChangePassword;
            }
            catch (Exception)
            {
                TempData["Status"] = (int)StatusMessageEnum.SomethingWentWrong;
            }
            return RedirectToPage("/Login");
        }
    }
}
