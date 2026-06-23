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
    public class SkillController : Controller
    {
        ISkillService skillService;
        public SkillController(ISkillService skill)
        {
            skillService = skill;
        }



        public IActionResult Skill()
        {
            ClsSkillVM model = new ClsSkillVM();
            model.Skill = new Tbskill();
            model.SkillList = skillService.GetAll();

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Save(ClsSkillVM model)
        {
            if (!ModelState.IsValid)
            {
                TempData["message"] = "NoAction";
                var errors = ModelState.Values.SelectMany(v => v.Errors)
                                 .Select(e => e.ErrorMessage)
                                 .ToList();
                TempData["errors"] = errors;

                model.SkillList = skillService.GetAll();
                return View("Skill", model);
            }

            string message = skillService.Save(model.Skill);
            if (message == "")
                TempData["message"] = "ActionDone";
            else
            {
                TempData["message"] = "NoAction";
                TempData["error"] = message;
            }

            return RedirectToAction("Skill");
        }

        public IActionResult Delete(int id)
        {
            string message = skillService.Delete(id);
            if (message == "")
                TempData["message"] = "ActionDone";
            else
            {
                TempData["message"] = "NoAction";
                TempData["error"] = message;
            }

            return RedirectToAction("Skill", "Skill");
        }
    }
}
