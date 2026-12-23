using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

using UserManager.Services;
using UserManager.Data.Models;
using UserManager.Enums;

namespace UserManager.Pages
{
    public class RegisterModel : PageModel
    {

        private UserService _userService;

        public RegisterModel(UserService userService)
        {
            _userService = userService;
        }
       

        [BindProperty]
        public InputModel Input { get; set; } = null!;

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                //foreach (var item in ModelState)
                //{
                //    foreach (var error in item.Value.Errors)
                //    {
                //        Console.WriteLine($"{item.Key}: {error.ErrorMessage}");
                //    }
                //}
                return Page();
            }
            var user = new AppUser
            {
                FirstName = Input.FirstName,
                LastName = Input.LastName,

                //the email and username are considered as one
                UserName = Input.Email,

                Email = Input.Email,
                Occupation = Input.Occupation,
                Company = Input.Company
            };

            var errors = await _userService.RegisterAsync(user, Input.Password);
            if(errors is null)
            {
                TempData["Status"] = StatusMessageEnum.SuccessRegister;
                return RedirectToPage("/login");
            }

            // excluding the username duplcation error since the email and username are considered as one 
            foreach (var error in errors.Where(e => e.Code != nameof(IdentityErrorDescriber.DuplicateUserName)))
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }
            return Page();
        }




        public class InputModel
        {
            [Required]
            [Display(Name = "First name")]
            [MaxLength(256)]
            public required string FirstName { get; set; }
            [Display(Name = "Last name")]
            [MaxLength(256)]
            public string? LastName { get; set; }


            [Required]
            [EmailAddress]
            [MaxLength(256)]
            public required string Email { get; set; }


            [MaxLength(256)]
            public string? Occupation { get; set; }
            [Display(Name = "Company name")]
            [MaxLength(256)]
            public string? Company { get; set; }


            [Required]
            [DataType(DataType.Password)]
            [MaxLength(256)]
            public required string Password { get; set; }
            [Required]
            [DataType(DataType.Password)]
            [Display(Name = "Confirm password")]
            [MaxLength(256)]
            [Compare(nameof(Password), ErrorMessage = "Passwords do not match.")]
            public required string ConfirmPassword { get; set; }

        }

    }


    

}
