using BLL.Interfaces;
using BLL.Repositories;
using DAL.DomainModel;
using Microsoft.AspNetCore.Mvc;

namespace CenterProject.Controllers
{
    public class GroupController : Controller
    {
        private readonly IGroupRepo groupRepo;

        public GroupController(IGroupRepo groupRepo)
        {
            this.groupRepo = groupRepo;
        }


        public IActionResult Index()
        {
             var groups= groupRepo.GetAll();
            return View(groups);
        }


        public IActionResult Create()
        {
            return View();
        }

        public IActionResult SaveCreate(Groupp group)
        {
            if (ModelState.IsValid)
            {
                groupRepo.Add(group);
                return RedirectToAction("Index");
            }

            return View("Create", group);
        }

        public IActionResult Detail(int id)
        {
            var group = groupRepo.GetById(id);
            return View(group);
        }

        public IActionResult Edit(int id)
        {
            var group = groupRepo.GetById(id);
            return View(group);
        }

        public IActionResult SaveEdit(Groupp group)
        {
            if (ModelState.IsValid)
            {
                groupRepo.Update(group);
                return RedirectToAction("index");
            }

            return View("Edit", group);
        }

        public IActionResult Delete(int id)
        {
            var group = groupRepo.GetById(id);
            if (group != null)
            {
                groupRepo.Delete(group);
            }
            return RedirectToAction("Index");
        }

    }
}
