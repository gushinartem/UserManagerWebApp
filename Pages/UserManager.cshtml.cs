using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq.Expressions;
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

        public async Task<IActionResult> OnGetAsync()
        {
            try
            {
                Users = await _userService.GetUsersAsync();
            }
            catch (Exception)
            {
                TempData["Status"] = StatusMessageEnum.SomethingWentWrong;   
            }
            return Page(); 
        }


        public async Task<IActionResult> OnPostBlock()
        {
            await _userService.BlockUsersAsync(checkedUserIds);
            SetFilters();
            return RedirectToPage();
        }


        public async Task<IActionResult> OnPostUnblock()
        {
            await _userService.UnBlockUsers(checkedUserIds);
            SetFilters();
            return RedirectToPage();
        }

        public IActionResult OnPostDelete()
        {
            SetFilters();
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostCleanUp()
        {
            Console.WriteLine("-------------------------------");
            foreach(var s in checkedUserIds)
            {
                Console.WriteLine(s);
            }
            Console.WriteLine("-------------------------------");
            await _userService.DeleteUnverifiedUsersAsync(checkedUserIds);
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
        }
    }

}
