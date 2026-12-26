using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq.Expressions;
using System.Net.Http.Headers;
using System.Security.Claims;
using UserManager.Data.Models;
using UserManager.Enums;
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


        public List<AppUserViewModel> Users { get; set; }

        [BindProperty]
        public List<string> checkedUserIds { get; set; }

        [BindProperty]
        public string FilterText { get; set; }

        [BindProperty]
        public string FilterStatus { get; set; }

        [BindProperty]
        public string FilterLogin { get; set; }

        [BindProperty]
        public string FilterRegister { get; set; }



        public string? VerifyLink { get; set; }

        public AppUserViewModel CurrentUser { get; set; }



        public async Task<IActionResult> OnGetAsync()
        {
            
            try
            {
                Users = await _userService.GetUsersAsync();
                CurrentUser = await _userService.GetUserAsync(User);
                var data = await _userService.CreateEmailTokenAsync(User);
                if(data is not null)
                {
                    VerifyLink = Url.Page("/EmailVerification", null, new { userId = data.Value.userId, token = data.Value.token });
                }
            }
            catch (Exception)
            {
                TempData["Status"] = StatusMessageEnum.SomethingWentWrong;   
            }
            return Page(); 
        }


        public async Task<IActionResult> OnPostBlock()
        {
            try
            {
                int rows = await _userService.BlockUsersAsync(checkedUserIds);
                if(rows == 1) TempData["Status"] = (int)StatusMessageEnum.UserBlocked;
                if(rows > 1) TempData["Status"] = (int)StatusMessageEnum.UsersBlocked;
            }
            catch (Exception)
            {
                TempData["Status"] = (int)StatusMessageEnum.SomethingWentWrong;
            }
            SetFilters();
            return RedirectToPage();
        }


        public async Task<IActionResult> OnPostUnblock()
        {
            try
            {
                int rows = await _userService.UnBlockUsers(checkedUserIds);
                if (rows == 1) TempData["Status"] = (int)StatusMessageEnum.UserUnblocked;
                if (rows > 1) TempData["Status"] = (int)StatusMessageEnum.UsersUnblocked;
            }
            catch (Exception)
            {
                TempData["Status"] = (int)StatusMessageEnum.SomethingWentWrong;
            }
            SetFilters();
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostDelete()
        {
            try
            {
                int rows = await _userService.DeleteUsersAsync(checkedUserIds);
                if (rows == 1) TempData["Status"] = (int)StatusMessageEnum.UserDeleted;
                if (rows > 1) TempData["Status"] = (int)StatusMessageEnum.UsersDeleted;
            }
            catch (Exception)
            {
                TempData["Status"] = (int)StatusMessageEnum.SomethingWentWrong;
            }
            SetFilters();
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostCleanUp()
        {
            try
            {
                int rows = await _userService.DeleteUnverifiedUsersAsync(checkedUserIds);
                if (rows == 1) TempData["Status"] = (int)StatusMessageEnum.UserUnverifiedDeleted;
                if (rows > 1) TempData["Status"] = (int)StatusMessageEnum.UsersUnverifiedDeleted;
            }
            catch (Exception)
            {
                TempData["Status"] = (int)StatusMessageEnum.SomethingWentWrong;
            }
            SetFilters();
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostLogoutAsync()
        {
            try
            {
                await _userService.LogoutAsync();
            }
            catch (Exception){
                
                TempData["Status"] = (int)StatusMessageEnum.SomethingWentWrong;
                return RedirectToPage();
            }
            return RedirectToPage("/login");
        }




        private void SetFilters()
        {
            TempData["filter-status"] = FilterStatus;
            TempData["filter-text"] = FilterText;
            TempData["filter-login"] = FilterLogin;
            TempData["filter-register"] = FilterRegister;

        }
    }

}
