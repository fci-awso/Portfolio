using BL;
using Domains;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Portfolio.Areas.Admin.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Portfolio.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    public class ServiceController : Controller
    {
        IServiceService serviceService;
        public ServiceController(IServiceService service)
        {
            serviceService = service;
        }



        public IActionResult Service()
        {
            ClsServiceVM model = new ClsServiceVM();
            model.Service = new Tbservice();
            model.ServiceList = serviceService.GetAll();

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(ClsServiceVM model, IFormFile ServiceImage, string OldServiceImage)
        {
            if (!ModelState.IsValid)
            {
                TempData["message"] = "NoAction";
                var errors = ModelState.Values.SelectMany(v => v.Errors)
                                 .Select(e => e.ErrorMessage)
                                 .ToList();
                TempData["errors"] = errors;

                model.ServiceList = serviceService.GetAll();
                return View("Service", model);
            }

            string message =  await serviceService.Save(model.Service, ServiceImage, OldServiceImage) + "";
            if (message == "")
                TempData["message"] = "ActionDone";
            else
            {
                TempData["message"] = "NoAction";
                TempData["error"] = message;
            }

            return RedirectToAction("Service");
        }

        public IActionResult Delete(int id)
        {
            string message = serviceService.Delete(id);
            if (message == "")
                TempData["message"] = "ActionDone";
            else
            {
                TempData["message"] = "NoAction";
                TempData["error"] = message;
            }
            return RedirectToAction("Service", "Service");
        }
    }
}
