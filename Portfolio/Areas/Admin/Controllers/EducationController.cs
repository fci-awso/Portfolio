using BL;
using Domains;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Portfolio.Areas.Admin.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Portfolio.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    public class EducationController : Controller
    {
        IEducationService educationService;
        public EducationController(IEducationService education)
        {
            educationService = education;
        }



        public IActionResult Education()
        {
            ClsEducationVM model = new ClsEducationVM();
            model.Education = new Tbeducation();
            model.EducationList = educationService.GetAll();

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Save(ClsEducationVM model)
        {
            if (!ModelState.IsValid || (model.Education.EducationStartDate > model.Education.EducationEndDate && !model.Education.EducationPresent))
            {
                TempData["message"] = "NoAction";
                var errors = ModelState.Values.SelectMany(v => v.Errors)
                                 .Select(e => e.ErrorMessage)
                                 .ToList();
                TempData["errors"] = errors;

                model.EducationList = educationService.GetAll();
                return View("Education", model);
            }

            string message = educationService.Save(model.Education);
            if (message == "")
                TempData["message"] = "ActionDone";
            else
            {
                TempData["message"] = "NoAction";
                TempData["error"] = message;
            }

            return RedirectToAction("Education");
        }

        public IActionResult Delete(int id)
        {
            string message = educationService.Delete(id);
            if (message == "")
                TempData["message"] = "ActionDone";
            else
            {
                TempData["message"] = "NoAction";
                TempData["error"] = message;
            }

            return RedirectToAction("Education", "Education");
        }
    }
}
