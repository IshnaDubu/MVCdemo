using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;
using WebApplication1.Services;
using WebApplication1.ViewModels;

namespace WebApplication1.Controllers;

public class StudentsController : Controller
{
    private readonly DemoStudentStore _store;

    public StudentsController(DemoStudentStore store)
    {
        _store = store;
    }

    public IActionResult Index()
    {
        return View(_store.GetAll());
    }

    public IActionResult Details(int id)
    {
        var student = _store.GetById(id);
        if (student is null) return NotFound();
        return View(student);
    }

    public IActionResult Create()
    {
        return View(new StudentCreateVM());
    }

    [HttpPost]
    public IActionResult Create(StudentCreateVM input)
    {
        if (!ModelState.IsValid) return View(input);

        _store.Add(new Student
        {
            Name = input.Name,
            Email = input.Email,
            Course = input.Course
        });

        return RedirectToAction(nameof(Index));
    }
}