using BL;
using Microsoft.AspNetCore.Mvc;
using Portfolio.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Portfolio.Controllers
{
    public class ProjectController : Controller
    {
        IProjectService projectService;
        public ProjectController(IProjectService project)
        {
            projectService = project;
        }



        public IActionResult ProjectDetails(int projectId)
        {
            ClsProjectDetailsVM model = new ClsProjectDetailsVM();
            model.Project = projectService.GetById(projectId);
            model.ProjectImages = projectService.GetProjectImages(projectId);

            return View(model);
        }
    }
}
