using GymSystem.DataSeeding;
using GymSystem.MailHelper;
using GymSystem.Services.Interfaces;
using GymSystem.ViewModels.AccountView;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace GymSystem.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly ImailService _imailService;

        public AccountController(UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            ImailService imailService)
        {
            this._userManager = userManager;
            this._signInManager = signInManager;
            this._imailService = imailService;
        }

        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]

        public async Task<IActionResult> Login(LoginViewModel login)
        {
            if (!ModelState.IsValid) return View(login);
            var user = await _userManager.FindByEmailAsync(login.Email);
            if (user is not null)
            {
                var result = await _signInManager.PasswordSignInAsync(user, login.Password, login.RememberMe, true);
                if (result.Succeeded)
                    return RedirectToAction("Index", "Home");
                if (result.IsLockedOut)
                {
                    ModelState.AddModelError("", "Account Is Locked ,Try Later");
                    return View(login);
                }


            }
            ModelState.AddModelError("", "Invalid Email or Password");
            return View(login);
        }

        [HttpPost,ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
             await _signInManager.SignOutAsync();
            return RedirectToAction("Login");
        }

        public IActionResult AccessDenied()
        {
            return View();
        }

        public IActionResult ForgetPassword()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> ForgetPassword(ForgetPasswordViewModel model)
        {
            if (!ModelState.IsValid) return View(model);
            var user = await _userManager.FindByEmailAsync(model.Email);

            if (user is not null)
            {
                var token = await _userManager.GeneratePasswordResetTokenAsync(user);

                var resetlink = Url.Action("ResetPassword", "Account", new { email = model.Email, token = token }, Request.Scheme);

                await _imailService.SendEmailAsync(new Email()
                {
                    To = model.Email,
                    Subject = "Reset Your Password",
                    Body = MailTemplate.ResetPassword(user.FirstName, resetlink)
                });

            }
            return RedirectToAction("CheckYourInbox");
        }
        public IActionResult CheckYourInbox()
        {
            return View();
        }

        public IActionResult ResetPassword(string email,string token)
        {
            if (email is null || token is null) return BadRequest();
            return View(new ResetPasswordViewModel() { Email = email,Token = token});
        }
        [HttpPost]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
        {
            if (!ModelState.IsValid) return View(model);
            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user is null) return View("Login");
            var result = await _userManager.ResetPasswordAsync(user, model.Token, model.NewPassword);
            if(result.Succeeded)
            {
                TempData["successMessage"] = "Password Changed, Please Login";
                return RedirectToAction("Login");
            }
            foreach(var err in result.Errors)
            {
                ModelState.AddModelError("", err.Description);

            }
            return View(model);
            
        }





    }
}
