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
    public class ExperienceController : Controller
    {
        IExperienceService experienceService;
        public ExperienceController(IExperienceService experience)
        {
            experienceService = experience;
        }



        public IActionResult Experience()
        {
            ClsExperienceVM model = new ClsExperienceVM();
            model.Experience = new Tbexperience();
            model.ExperienceList = experienceService.GetAll();

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Save(ClsExperienceVM model)
        {
            if (!ModelState.IsValid || (model.Experience.ExperienceStartDate > model.Experience.ExperienceEndDate && !model.Experience.ExperiencePresent))
            {
                TempData["message"] = "NoAction";
                var errors = ModelState.Values.SelectMany(v => v.Errors)
                                 .Select(e => e.ErrorMessage)
                                 .ToList();
                TempData["errors"] = errors;

                model.ExperienceList = experienceService.GetAll();
                return View("Experience", model);
            }

            string message = experienceService.Save(model.Experience);
            if (message == "")
                TempData["message"] = "ActionDone";
            else
            {
                TempData["message"] = "NoAction";
                TempData["error"] = message;
            }

            return RedirectToAction("Experience");
        }

        public IActionResult Delete(int id)
        {
            string message = experienceService.Delete(id);
            if (message == "")
                TempData["message"] = "ActionDone";
            else
            {
                TempData["message"] = "NoAction";
                TempData["error"] = message;
            }

            return RedirectToAction("Experience", "Experience");
        }



        public IActionResult ExperienceDetails(int experienceId)
        {
            ClsExperienceDetailVM model = new ClsExperienceDetailVM();
            model.Experience = experienceService.GetById(experienceId);
            model.ExperienceDetails = experienceService.GetExperienceDetails(experienceId);

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SaveDetail(int experienceId, string Detail, string oldDetail)
        {
            if (experienceId != 0)
            {
                if (string.IsNullOrEmpty(oldDetail))
                {
                    string message = experienceService.Add(experienceId, Detail) + "";
                    if (message == "")
                        TempData["message"] = "ActionDone";
                    else
                    {
                        TempData["message"] = "NoAction";
                        TempData["error"] = message;
                    }
                }
                else
                {
                    string message = experienceService.Edit(experienceId, Detail, oldDetail) + "";
                    if (message == "")
                        TempData["message"] = "ActionDone";
                    else
                    {
                        TempData["message"] = "NoAction";
                        TempData["error"] = message;
                    }
                }

                ClsExperienceDetailVM model = new ClsExperienceDetailVM();
                model.Experience = experienceService.GetById(experienceId);
                model.ExperienceDetails = experienceService.GetExperienceDetails(experienceId);

                return Redirect("/Admin/Experience/ExperienceDetails?experienceId=" + experienceId);
            }

            return RedirectToAction("Experience");
        }

        public IActionResult DeleteDetail(int experienceId, string Detail)
        {
            if (experienceId != 0)
            {
                string message = experienceService.Delete(experienceId, Detail);
                if (message == "")
                    TempData["message"] = "ActionDone";
                else
                {
                    TempData["message"] = "NoAction";
                    TempData["error"] = message;
                }

                ClsExperienceDetailVM model = new ClsExperienceDetailVM();
                model.Experience = experienceService.GetById(experienceId);
                model.ExperienceDetails = experienceService.GetExperienceDetails(experienceId);

                return Redirect("/Admin/Experience/ExperienceDetails?experienceId=" + experienceId);
            }

            return RedirectToAction("Experience");
        }
    }
}
