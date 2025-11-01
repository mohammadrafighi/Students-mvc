using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MvcStudent.Models;

namespace MvcStudent.Controllers
{
    public class StudentController : Controller
    {
        StudentRepository repository = new StudentRepository();
        public IActionResult Index()
        {
            var students = repository.GetAll();
            return View(students);
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(Student student)
        {
            repository.Add(student);
            return RedirectToAction("Index");
        }
        public IActionResult Edit(int id)
        {
            var student = repository.GetbyId(id);
            return View(student);
        }
        [HttpPost]
        public IActionResult Edit(Student student)
        {
            repository.Update(student);
            return RedirectToAction("Index");
        }
        [HttpPost]
        public IActionResult Deleting(int id)
        {
            repository.Delete(id);
            return RedirectToAction("Index");
        }
    }
}
