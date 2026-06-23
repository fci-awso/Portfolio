using BL;
using Microsoft.AspNetCore.Mvc;
using Portfolio.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Portfolio.Controllers
{
    public class HomeController : Controller
    {
        ISkillService skillService;
        IEducationService educationService;
        IExperienceService experienceService;
        IFieldService fieldService;
        IProjectService projectService;
        IServiceService serviceService;
        IAboutService aboutService;
        IContactService contactService;
        ISettingService settingService;
        public HomeController(ISkillService skill, IEducationService education, IExperienceService experience, IFieldService field, IServiceService service, IProjectService project, IAboutService about, IContactService contact, ISettingService setting)
        {
            skillService = skill;
            educationService = education;
            experienceService = experience;
            fieldService = field;
            serviceService = service;
            projectService = project;
            aboutService = about;
            contactService = contact;
            settingService = setting;
        }



        public IActionResult Index()
        {
            ClsIndexVM model = new ClsIndexVM();

            int SkillCount = skillService.GetAll().Count;
            if (SkillCount % 2 == 0)
            {
                model.SkillListGroup1 = skillService.GetAll().Take(SkillCount / 2).ToList();
                model.SkillListGroup2 = skillService.GetAll().Skip(SkillCount / 2).ToList();
            }
            else
            {
                // if 7
                model.SkillListGroup1 = skillService.GetAll().Take((SkillCount / 2) + 1).ToList();  // 4
                model.SkillListGroup2 = skillService.GetAll().Skip((SkillCount / 2) + 1).ToList();   // skip 4
            }

            model.EducationList = educationService.GetAll();
            model.ExperienceList = experienceService.GetAll();
            model.ExperienceDetailList = experienceService.GetExperienceDetails();
            model.ProjectList = projectService.GetAll();
            model.FieldList = fieldService.GetAll().Where(field => model.ProjectList.Any(project => project.FieldId == field.FieldId)).ToList();
            model.ServiceList = serviceService.GetAll();
            model.About = aboutService.GetAll();
            model.Contact = contactService.GetAll();
            model.Setting = settingService.GetAll();

            model.ProjectCount = model.ProjectList.Where(a => !a.ProjectPresent).Count();
            model.TotalWorkHour = model.ProjectList.Where(a => !a.ProjectPresent).Sum(a => a.ProjectWorkHour);

            return View(model);
        }
    }
}
