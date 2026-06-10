using CenterProject.Helpers;
using CenterProject.ViewModel;
using DAL.DomainModel;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace CenterProject.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signIn;

        public AccountController(UserManager<ApplicationUser> userManager ,SignInManager<ApplicationUser> signIn)
        {
            _userManager = userManager;
           _signIn = signIn;
        }


        public IActionResult SignUp()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> SignUp(SignUpViewModel model)
        {
            if(ModelState.IsValid)
            {

                
                    var userDB = new ApplicationUser()
                    {
                        UserName = model.Email.Split('@')[0],        
                        Email = model.Email,
                        IsAgree = model.IsAgree,
                    };

                    var result = await _userManager.CreateAsync(userDB, model.Password);
                if (result.Succeeded)
                {
                    await _userManager.AddToRoleAsync(userDB, "Student");
                    return RedirectToAction("Login");
                }

                    foreach (var error in result.Errors)
                    {
                        ModelState.AddModelError(string.Empty, error.Description);
                    }
          
                   
            }

            return View(model);

        }


        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {

            if (ModelState.IsValid)
            {
                var user = await _userManager.FindByEmailAsync(model.Email);

                if(user is not null)
                {
                    var flag = await _userManager.CheckPasswordAsync(user, model.Password);
                   
                    if(flag)
                    {
                        var result = await _signIn.PasswordSignInAsync(user, model.Password, model.RemmberMe, false);
                        if (result.Succeeded)
                            return RedirectToAction("index", "Student");
                    }
                         
                }

                ModelState.AddModelError(string.Empty, "Invalid Login");
            }
            return View();
        }

        public async Task<IActionResult> LogOut()
        {
            await _signIn.SignOutAsync();
            return RedirectToAction("Login");
        }

        public IActionResult ForgetPassword()
        {
            return View();
        }



        [HttpPost]
        public async Task<IActionResult> SendResetPassword(ForgetPasswordViewModel vm)
        {


            if (ModelState.IsValid)
            {

                var user = await _userManager.FindByEmailAsync(vm.Email);

                if(user is not null)
                {


                    var token = await _userManager.GeneratePasswordResetTokenAsync(user);

                    var ResetPassUrl = Url.Action("ResetPassword", "Account", new { Email = vm.Email, token } , Request.Scheme);
                    // create obj from email class --

                    var email = new Email()
                    {
                        subj = "Reset Password",
                        Reciption = vm.Email,
                        body= ResetPassUrl
                    };

                    EmailSettings.SendEmil(email);


                    return RedirectToAction("checkBox");

                }

            }


            return View(vm);
        }



        public IActionResult checkBox()
        {
            return View();
        }


        public IActionResult ResetPassword(string email , string token)
        {

            TempData["email"] = email;
            TempData["token"] = token;

            return View();
        }


        [HttpPost]
        public async Task<IActionResult> ResetPassword(ResetViewModel vm)
        {

            if (ModelState.IsValid)
            {
                string email = TempData["email"] as string;
                string token = TempData["token"] as string;

                var user = await _userManager.FindByEmailAsync(email);

                var result = await _userManager.ResetPasswordAsync(user, token, vm.Password);

                if (result is not null)
                    return RedirectToAction(nameof(Login));
            }

            return View(vm);
        }

    }
}
