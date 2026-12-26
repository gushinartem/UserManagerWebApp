using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.Data.Common;
using UserManager.Data.Models;
using UserManager.Enums;
using UserManager.Services;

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

        public IActionResult OnGet()
        {
            if (_userService.IsLoggedIn(User))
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
            try
            {
                var errors = await _userService.RegisterAsync(user, Input.Password);
                if (errors is null)
                {
                    TempData["Status"] = (int)StatusMessageEnum.SuccessRegister;
                    return RedirectToPage("/login");
                }
                // excluding the username duplcation error since the email and username are considered as one 
                foreach (var error in errors.Where(e => e.Code != nameof(IdentityErrorDescriber.DuplicateUserName)))
                {
                    Console.WriteLine(error.Description);
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }

            // result.errors already return the email duplication error 
            // it's just code base check
            // this catches the database error
            catch (DbUpdateException ex) when (ex.InnerException is SqliteException { SqliteExtendedErrorCode: 2067 })
            {
                TempData["Status"] = (int)StatusMessageEnum.EmailAlreadyExist;
            }
            catch(Exception)
            {
                TempData["Status"] = (int)StatusMessageEnum.SomethingWentWrong;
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
