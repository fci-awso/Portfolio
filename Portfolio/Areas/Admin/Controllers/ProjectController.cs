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
    public class ProjectController : Controller
    {
        IProjectService projectService;
        IFieldService fieldService;
        public ProjectController(IProjectService project, IFieldService field)
        {
            projectService = project;
            fieldService = field;
        }



        public IActionResult Project()
        {
            ViewBag.Fields = fieldService.GetAll();

            ClsProjectVM model = new ClsProjectVM();
            model.Project = new Tbproject();
            model.ProjectList = projectService.GetAll();

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(ClsProjectVM model, IFormFile ProjectImage, string OldProjectImage)
        {
            ViewBag.Fields = fieldService.GetAll();

            if (!ModelState.IsValid || (model.Project.ProjectStartDate > model.Project.ProjectEndDate && !model.Project.ProjectPresent))
            {
                TempData["message"] = "NoAction";
                var errors = ModelState.Values.SelectMany(v => v.Errors)
                                 .Select(e => e.ErrorMessage)
                                 .ToList();
                TempData["errors"] = errors;

                model.ProjectList = projectService.GetAll();
                return View("Project", model);
            }

            string message = await projectService.Save(model.Project, ProjectImage, OldProjectImage) + "";
            if (message == "")
                TempData["message"] = "ActionDone";
            else
            {
                TempData["message"] = "NoAction";
                TempData["error"] = message;
            }

            return RedirectToAction("Project");
        }

        public IActionResult Delete(int id)
        {
            ViewBag.Fields = fieldService.GetAll();

            string message = projectService.Delete(id);
            if (message == "")
                TempData["message"] = "ActionDone";
            else
            {
                TempData["message"] = "NoAction";
                TempData["error"] = message;
            }
            return RedirectToAction("Project");
        }



        public IActionResult ProjectImages(int projectId)
        {
            ClsProjectImagesVM model = new ClsProjectImagesVM();
            model.Project = projectService.GetById(projectId);
            model.ProjectImages = projectService.GetProjectImages(projectId);

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveImages(int ProjectId, List<IFormFile> ProjectImages)
        {
            if (ProjectId != 0)
            {
                string message = await projectService.Save(ProjectId, ProjectImages) + "";
                if (message == "")
                    TempData["message"] = "ActionDone";
                else
                {
                    TempData["message"] = "NoAction";
                    TempData["error"] = message;
                }

                ClsProjectImagesVM model = new ClsProjectImagesVM();
                model.Project = projectService.GetById(ProjectId);
                model.ProjectImages = projectService.GetProjectImages(ProjectId);

                return Redirect("/Admin/Project/ProjectImages?projectId=" + ProjectId);
            }

            return RedirectToAction("Project");
        }

        public IActionResult DeleteImage(int projectId, string imageName)
        {
            if (projectId != 0)
            {
                string message = projectService.Delete(projectId, imageName);
                if (message == "")
                    TempData["message"] = "ActionDone";
                else
                {
                    TempData["message"] = "NoAction";
                    TempData["error"] = message;
                }

                ClsProjectImagesVM model = new ClsProjectImagesVM();
                model.Project = projectService.GetById(projectId);
                model.ProjectImages = projectService.GetProjectImages(projectId);

                return Redirect("/Admin/Project/ProjectImages?projectId=" + projectId);
            }

            return RedirectToAction("Project");
        }
    }
}
