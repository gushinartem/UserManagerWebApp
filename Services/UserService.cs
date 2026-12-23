using Microsoft.AspNetCore.Identity;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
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
            try
            {
                var result = await _userManager.CreateAsync(user, password);

                if (result.Succeeded)
                {
                    return null;
                }
                return result.Errors;
            }
            catch (DbUpdateException ex) when (ex.InnerException is SqliteException {  SqliteExtendedErrorCode: 2067})
            {
                return new List<IdentityError>() { new IdentityError { Description = "This email already exist." } };
            }
        }

        public async Task<string?> LogInAsync(string email , string password , bool rememberMe)
        {
            var user = await _userManager.FindByEmailAsync(email);

            if(user is null || !await _userManager.CheckPasswordAsync(user,password))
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


        public async void LogoutAsync()
        {
            await _singinManager.SignOutAsync();
        }
    }
}
