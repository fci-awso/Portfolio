using BL;
using Domains;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Portfolio.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    public class AboutController : Controller
    {
        IAboutService aboutService;
        public AboutController(IAboutService about)
        {
            aboutService = about;
        }



        public IActionResult About()
        {
            return View(aboutService.GetAll());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Save(Tbabout about)
        {
            if (!ModelState.IsValid)
            {
                TempData["message"] = "NoAction";
                var errors = ModelState.Values.SelectMany(v => v.Errors)
                                 .Select(e => e.ErrorMessage)
                                 .ToList();
                TempData["errors"] = errors;

                return View("About", about);
            }

            string message = aboutService.Save(about);
            if (message == "")
                TempData["message"] = "ActionDone";
            else
            {
                TempData["message"] = "NoAction";
                TempData["error"] = message;
            }

            return Redirect("/Admin/Home/Index");
        }
    }
}
