using BL;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Portfolio.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    public class DashboardController : Controller
    {
        IEducationService educationService;
        IExperienceService experienceService;
        IServiceService serviceService;
        IFieldService fieldService;
        IProjectService projectService;
        ISkillService skillService;
        public DashboardController(IEducationService education, IExperienceService experience,IServiceService service, IFieldService field, IProjectService project, ISkillService skill)
        {
            educationService = education;
            experienceService = experience;
            serviceService = service;
            fieldService = field;
            projectService = project;
            skillService = skill;
        }



        public IActionResult Index()
        {
            ViewBag.EducationCount = educationService.GetAll().Count;
            ViewBag.ExperienceCount = experienceService.GetAll().Count;
            ViewBag.ServiceCount = serviceService.GetAll().Count;
            ViewBag.FieldCount = fieldService.GetAll().Count;
            ViewBag.ProjectCount = projectService.GetAll().Count;
            ViewBag.SkillCount = skillService.GetAll().Count;

            return View();
        }
    }
}
