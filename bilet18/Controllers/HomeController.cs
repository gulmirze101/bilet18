using System.Diagnostics;
using bilet18.Contexts;
using bilet18.ViewModels.EmployeeViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace bilet18.Controllers
{
    public class HomeController(AppDbContext _context) : Controller
    {
        

        public async Task<IActionResult> Index()
        {
            var employees = await _context.Employees.Select(x => new EmployeeGetVM
            {
                Id = x.Id,
                Name = x.Name,
                Description = x.Description,
                ImagePath = x.ImagePath,
                JobName = x.Job.Name
            }).ToListAsync();
            return View(employees);
        }


    }
}
