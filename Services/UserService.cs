using Microsoft.AspNetCore.Identity;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration.UserSecrets;
using System.ComponentModel;
using System.Data.Common;
using System.Diagnostics;
using System.Net.NetworkInformation;
using System.Reflection.Metadata.Ecma335;
using System.Security.Claims;
using UserManager.Data.Models;
namespace UserManager.Services
{
    public class UserService
    {
        private UserManager<AppUser> _userManager;
        private SignInManager<AppUser> _singinManager;

        public UserService(UserManager<AppUser> userManager, SignInManager<AppUser> singinManager)
        {
            _userManager = userManager;
            _singinManager = singinManager;
        }

        public async Task<IEnumerable<IdentityError>?> RegisterAsync(AppUser user, string password)
        {
            var result = await _userManager.CreateAsync(user, password);
            if (result.Succeeded)
            {
                return null;
            }
            return result.Errors;
            
        }

        public async Task<string?> LogInAsync(string email , string password , bool rememberMe)
        {
             var user = await _userManager.FindByEmailAsync(email);

             if (user is null || !await _userManager.CheckPasswordAsync(user, password))
             {
                return "Wrong email or password";
             }

             if (user.IsBlocked)
             {
                return "Your account is blocked!";
             }
             user.LastLoginTime = DateTime.UtcNow;
             await _userManager.UpdateAsync(user);
             await _singinManager.SignInAsync(user, rememberMe);
             return null;
        }


        public bool IsLoggedIn(ClaimsPrincipal user)
        {
            return _singinManager.IsSignedIn(user);
        }


        public async Task LogoutAsync()
        {
            await _singinManager.SignOutAsync();         
        }


        public async Task<(string userId , string token)?> GetResetPasswordTokenAsync(string email)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user is null) return null;

            return (user.Id, await _userManager.GeneratePasswordResetTokenAsync(user));
        }
        public async Task<bool> ResetPasswordAsync(string userId , string token , string password)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user is null) return false;
            var result = await _userManager.ResetPasswordAsync(user, token, password);
            return result.Succeeded ? true : false;
        }


        public async Task<AppUserViewModel> GetUserAsync(ClaimsPrincipal principal)
        {
            var user = await  _userManager.GetUserAsync(principal);
            return new AppUserViewModel
            {
                Id = user.Id,
                FullName = user.LastName == null ? user.FirstName : user.LastName + ", " + user.FirstName,
                Email = user.Email!,
                Details = user.Occupation == null
                            ? (user.Company ?? "N/A")
                            : user.Company == null
                                ? user.Occupation
                                : user.Occupation + ", " + user.Company,
                Status = user.IsBlocked ? "Blocked" : user.EmailConfirmed ? "Active" : "Unverified",
                LastLoginTime = user.LastLoginTime,
                RegistrationTime = user.RegistrationTime
            };
        }

        public async Task<List<AppUserViewModel>?> GetUsersAsync()
        {
            return await _userManager.Users
                    .OrderByDescending(u => u.LastLoginTime)
                    .Select(u => new AppUserViewModel
                    {
                        Id = u.Id,
                        FullName = u.LastName == null ? u.FirstName : u.LastName + ", " + u.FirstName,
                        Email = u.Email!,
                        Details = u.Occupation == null 
                            ? (u.Company ?? "N/A") 
                            : u.Company == null
                                ? u.Occupation
                                : u.Occupation + ", " + u.Company,
                        Status = u.IsBlocked ? "Blocked" : u.EmailConfirmed ? "Active" : "Unverified",
                        LastLoginTime = u.LastLoginTime,
                        RegistrationTime = u.RegistrationTime
                    }).ToListAsync();
        }



        // ExecuteUpdate async craetes one whole sql query to the database
        public async Task<int> BlockUsersAsync(List<string> usersId)
        {
                return await _userManager.Users.Where(u => usersId.Contains(u.Id) && !u.IsBlocked)
                .ExecuteUpdateAsync(s => s.SetProperty(u => u.IsBlocked, true)); 
        }
        public async Task<int> UnBlockUsers(List<string> usersId)
        {
            return await _userManager.Users.Where(u => usersId.Contains(u.Id) && u.IsBlocked)
                .ExecuteUpdateAsync(s => s.SetProperty(u => u.IsBlocked, false));
        }

        public async Task<int> DeleteUsersAsync(List<string> usersId)
        {
            return await _userManager.Users.Where(u => usersId.Contains(u.Id))
                .ExecuteDeleteAsync();
        }

        public async Task<int> DeleteUnverifiedUsersAsync(List<string> usersId)
        {
            return await _userManager.Users.Where(u => usersId.Contains(u.Id) && !u.EmailConfirmed && !u.IsBlocked)
                .ExecuteDeleteAsync();
        }


        public async Task<(string userId, string token)?> CreateEmailTokenAsync(ClaimsPrincipal principal)
        {
            var user = await _userManager.GetUserAsync(principal);
            if (user is null || user.EmailConfirmed) return null;

            var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
            return (user.Id, token);
        }

        public async Task<bool> ConfirmEmailAsync(string userId, string token)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user is null) return false;

            var result = await _userManager.ConfirmEmailAsync(user, token);
            return result.Succeeded;
        }


    }
}
