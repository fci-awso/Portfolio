using BL;
using Domains;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Portfolio.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    public class SettingController : Controller
    {
        ISettingService settingService;
        IUserService userService;
        public SettingController(ISettingService setting, IUserService user)
        {
            settingService = setting;
            userService = user;
        }



        public IActionResult Setting()
        {
            return View(settingService.GetAll());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(Tbsetting setting, IFormFile PersonalImage, string OldPersonalImage, IFormFile BackgroundImage, string OldBackgroundImage, IFormFile Logo, string OldLogo, IFormFile File, string OldFile)
        {
            if (!ModelState.IsValid)
            {
                TempData["message"] = "NoAction";
                var errors = ModelState.Values.SelectMany(v => v.Errors)
                                 .Select(e => e.ErrorMessage)
                                 .ToList();
                TempData["errors"] = errors;

                return View("Setting", setting);
            }

            string message = await settingService.Save(setting, PersonalImage, OldPersonalImage, BackgroundImage, OldBackgroundImage, Logo, OldLogo, File, OldFile) + "";
            if (message == "")
                TempData["message"] = "ActionDone";
            else
            {
                TempData["message"] = "NoAction";
                TempData["error"] = message;
            }

            return Redirect("/Admin/Home/Index");
        }



        public IActionResult ChangePassword()
        {
            return View(userService.GetAll().FirstOrDefault());
        }
        [HttpPost]
        public IActionResult SavePassword(Tbuser user, string password, string repassword)
        {
            if (password.Trim() != repassword.Trim())
            {
                TempData["message"] = "Error";
                TempData["error"] = "Password does not match";
                return View("ChangePassword", user);
            }
            else
            {
                string message = userService.Save(user);
                if (message == "")
                    TempData["message"] = "ActionDone";
                else
                {
                    TempData["message"] = "NoAction";
                    TempData["error"] = message;
                    return View("ChangePassword", user);
                }
            }

            return Redirect("/Admin/Home/Index");
        }
    }
}
