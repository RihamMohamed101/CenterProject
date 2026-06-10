using AutoMapper;
using BLL.Interfaces;
using CenterProject.ViewModel;
using DAL.DomainModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CenterProject.Controllers
{

    [Authorize]
    public class StudentController : Controller
    {

        private readonly IStudentRepo _studentRepo;
        private readonly IMapper _mapper;

        public StudentController(IStudentRepo student , IMapper mapper)
        {
           _studentRepo = student;
            _mapper = mapper;
        }

       public IActionResult Index(string searchinp)
        {

            


            if (!string.IsNullOrEmpty(searchinp))
            {
               var students = _studentRepo.Search(searchinp.ToLower());
                return View(students);
            }

            else
            {
              var students= _studentRepo.GetAll();
                return View(students);
            }
           
        }

        public IActionResult Create()
        {
            return View();
        }

        public IActionResult SaveCreate(StudentViewModel stdVm)
        {
            if (ModelState.IsValid)
            {
                var student = _mapper.Map<Student>(stdVm);
                _studentRepo.Add(student);
                return RedirectToAction("Index");
            }

            return View("Create", stdVm);
        }

        public IActionResult Detail(int id)
        {
            var student = _studentRepo.GetById(id);
            return View(student);
        }

        public IActionResult Edit(int id)
        {
            var student = _studentRepo.GetById(id);
            return View(student);
        }

        public IActionResult SaveEdit(Student std)
        {
            if (ModelState.IsValid)
            {
                _studentRepo.Update(std);
                return RedirectToAction("index");
            }

            return View("Edit", std);
        }

        public IActionResult Delete(int id)
        {
            var student = _studentRepo.GetById(id);
            if (student != null)
            {
                _studentRepo.Delete(student);
            }
            return RedirectToAction("Index");
        }

    }
}
