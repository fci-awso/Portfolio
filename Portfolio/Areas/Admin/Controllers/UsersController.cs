using BL;
using Domains;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Portfolio.Models;
using Portfolio.Areas.Admin.Models;

namespace Portfolio.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class UsersController : Controller
    {
        UserManager<IdentityUser> userManager;
        SignInManager<IdentityUser> signinManager;
        IUserService userService;
        public UsersController(UserManager<IdentityUser> manager, SignInManager<IdentityUser> signManager, IUserService user)
        {
            userManager = manager;
            signinManager = signManager;
            userService = user;
        }



        public IActionResult Login(string ReturnUrl)
        {
            return View(new ClsUserModel()
            {
                ReturnUrl = ReturnUrl
            });
        }

        [HttpPost]
        public async Task<IActionResult> Login(ClsUserModel model)
        {
            try
            {
                if ((model.UserName == "" || model.UserName == null) || ((model.Password == "" || model.Password == null)))
                {
                    return View("Login", model);
                }
                else
                {
                    Tbuser myUser = userService.GetAll().Where(a => a.Username == model.UserName && a.Password == model.Password).FirstOrDefault();

                    if (myUser == null)
                    {
                        TempData["message"] = "Error";
                        TempData["error"] = "username or password is wrong";
                        return View("Login", model);
                    }
                    else
                    {
                        string userData = myUser.UserId + ";" + myUser.Username + ";" + myUser.Password;
                        HttpContext.Session.SetObjectAsJson("User", userData);

                        var result = await signinManager.PasswordSignInAsync("computerprogramprojects@gmail.com", "AdminICT@123456", true, true);

                        if (string.IsNullOrEmpty(model.ReturnUrl))
                            model.ReturnUrl = "/Admin/Home/Index";

                        if (result.Succeeded)
                            return Redirect(model.ReturnUrl);
                        else
                            return View("Login", model);
                    }
                }
            }
            catch (Exception)
            {
                return View(new ClsUserModel());
            }
        }

        public async Task<IActionResult> LogOut()
        {
            HttpContext.Session.SetObjectAsJson("User", "");

            await signinManager.SignOutAsync();
            return Redirect("/Admin/Users/Login");
        }

        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}
