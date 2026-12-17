using C48MVCProjectG01.MailHelpers;
using C48MVCProjectG01.ViewModels.AccountViewModels;
using Gym_ManagementSystem__1.Entitys.Identity;
using Gym_ManagementSystem__1.Services.InterFaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Reflection.Metadata.Ecma335;

namespace Gym_ManagementSystem__1.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IMailService _mailService;

        public AccountController(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager,IMailService mailService)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _mailService = mailService;
        }
        #region login
        [HttpGet, AllowAnonymous]
        public IActionResult Login()
        {
            return View();

        }
        [HttpPost, ValidateAntiForgeryToken, AllowAnonymous]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid) return View(model);
            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user is not null)
            {
                var result = await _signInManager.PasswordSignInAsync(user, model.Password, model.RememberMe, lockoutOnFailure: true);
                if (result.Succeeded)
                    return RedirectToAction("Index", "Home");
                if (result.IsLockedOut)
                {
                    ModelState.AddModelError(string.Empty, "Your account is locked out. Please try again later.");
                    return View(model);
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "Invalid login attempt.");
                    return View(model);
                }

            }
            else
            {
                ModelState.AddModelError(string.Empty, "Invalid login attempt.");
                return View(model);
            }
        }
        #endregion
        #region Logout 
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction(nameof(Login));
        }


        #endregion
        #region Forget Password
        [HttpGet,AllowAnonymous]
        public IActionResult ForgetPassword()=> View();
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgetPassword(ForgetPasswordViewModel model)
        {
            if (!ModelState.IsValid) return View(model);
            var user = await _userManager.FindByEmailAsync(model.Email);
            if(user is not null)
            {
                var token = await _userManager.GeneratePasswordResetTokenAsync(user);
                var resetLink = Url.Action("ResetPassword", "Account ",
                    new { email = model.Email, token }, Request.Scheme);
                //mailservice 
                await _mailService.SendEmail(new
                {
                    To=model.Email,
                    Subject="Reset Your Password",
                    Body=EmailTemplates.ResetPassword(user.FristName,resetLink)
                });
            }
            return RedirectToAction(nameof(CheckYourInbox));
        }
        [HttpGet, AllowAnonymous]
        public IActionResult CheckYourInbox() => View();
        #endregion

    }
}
