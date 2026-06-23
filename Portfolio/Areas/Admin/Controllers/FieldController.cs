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
    public class FieldController : Controller
    {
        IFieldService fieldService;
        public FieldController(IFieldService field)
        {
            fieldService = field;
        }



        public IActionResult Field()
        {
            ClsFieldVM model = new ClsFieldVM();
            model.Field = new Tbfield();
            model.FieldList = fieldService.GetAll();

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Save(ClsFieldVM model)
        {
            if (!ModelState.IsValid)
            {
                TempData["message"] = "NoAction";
                var errors = ModelState.Values.SelectMany(v => v.Errors)
                                 .Select(e => e.ErrorMessage)
                                 .ToList();
                TempData["errors"] = errors;

                model.FieldList = fieldService.GetAll();
                return View("Field", model);
            }

            string message = fieldService.Save(model.Field);
            if (message == "")
                TempData["message"] = "ActionDone";
            else
            {
                TempData["message"] = "NoAction";
                TempData["error"] = message;
            }

            return RedirectToAction("Field");
        }

        public IActionResult Delete(int id)
        {
            string message = fieldService.Delete(id);
            if (message == "")
                TempData["message"] = "ActionDone";
            else
            {
                TempData["message"] = "NoAction";
                TempData["error"] = message;
            }

            return RedirectToAction("Field", "Field");
        }
    }
}
