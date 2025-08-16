using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentPortal.Data;
using StudentPortal.Models;
using StudentPortal.Models.Entities;

namespace StudentPortal.Controllers
{
    public class StudentsController : Controller
    {
        private readonly ApplicationDbContext dbContext;
        public StudentsController(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        [HttpGet]
        public IActionResult Add()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Add(AddStudentViewModel addStudentViewModel)
        {
            var Student = new Student()
            {
                Name = addStudentViewModel.Name,
                Email = addStudentViewModel.Email,
                Phone= addStudentViewModel.Phone,
                Subscribed=addStudentViewModel.Subscribed
            };

            await dbContext.Students.AddAsync(Student);
            await dbContext.SaveChangesAsync();

            return View();
        }

        [HttpGet]
        public async Task<IActionResult> Dsiplay()
        {
           var Students = await dbContext.Students.ToListAsync();

            //return View();
        }
    }
}
