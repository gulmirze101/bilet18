using System.Threading.Tasks;
using bilet18.Contexts;
using bilet18.Helpers;
using bilet18.Models;
using bilet18.ViewModels.EmployeeViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace bilet18.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class EmployeeController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _enviroment;
        private readonly string _folderPath;

        public EmployeeController(AppDbContext context, IWebHostEnvironment enviroment)
        {
            _context = context;
            _enviroment = enviroment;
            _folderPath = Path.Combine(enviroment.WebRootPath, "images");
        }

        public async Task<IActionResult> Index()
        {
            var employees = await _context.Employees.Select(x=>new EmployeeGetVM{
                Id = x.Id,
                Name = x.Name,
                Description = x.Description,
                ImagePath = x.ImagePath,
                JobName = x.Job.Name
            }).ToListAsync();
            return View(employees);
        }
        public async Task<IActionResult> Create()
        {
            await _sendJobsWithViewBag();
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(EmployeeCreateVM vm)
        {
            await _sendJobsWithViewBag();
            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            var isExistJob = await _context.Jobs.AnyAsync(x => x.Id == vm.JobId);
            if (!isExistJob)
            {
                ModelState.AddModelError("JobId", "Job does not exist");
                return View(vm);
            }

            if (!vm.Image.CheckSize(2))
            {
                ModelState.AddModelError("Image", "Maximum Image size is 2mb");
                return View(vm);
            }

            if (!vm.Image.CheckType("image"))
            {
                ModelState.AddModelError("Image", "File should be an image");
                return View(vm);
            }

            string uniqueFileName = await vm.Image.FileUploadAsync(_folderPath);

            Employee employee = new()
            {
                Name  = vm.Name,
                Description = vm.Description,
                ImagePath = uniqueFileName,
                JobId = vm.JobId
            };

            await _context.Employees.AddAsync(employee);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));

        }

        public async Task<IActionResult> UpdateAsync(int id)

        {
            var existingEmployee = await _context.Employees.FindAsync(id);
            if(existingEmployee is null)
            {
                return BadRequest();
            }

            EmployeeUpdateVM vm = new()
            {
                Id = existingEmployee.Id,
                Description = existingEmployee.Description,
                Name = existingEmployee.Name,
                JobId = existingEmployee.JobId
                
            };


            await _sendJobsWithViewBag();
            return View(vm);
        }
        [HttpPost]
        public async Task<IActionResult> Update(EmployeeUpdateVM vm)
        {
            await _sendJobsWithViewBag();
            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            var isExistJob = await _context.Jobs.AnyAsync(x => x.Id == vm.JobId);
            if (!isExistJob)
            {
                ModelState.AddModelError("JobId", "Job does not exist");
                return View(vm);
            }

            if (!vm.Image?.CheckSize(2) ?? false)
            {
                ModelState.AddModelError("Image", "Maximum Image size is 2mb");
                return View(vm);
            }

            if (!vm.Image?.CheckType("image")??false)
            {
                ModelState.AddModelError("Image", "File should be an image");
                return View(vm);
            }

            var existEmp = await _context.Employees.FindAsync(vm.Id);

            if (existEmp is null)
                return NotFound();

            
            
            if(vm.Image is { })
            {
            string uniqueFileName = await vm.Image.FileUploadAsync(_folderPath);
                existEmp.ImagePath = uniqueFileName;
            }


            existEmp.Description = vm.Description;
            existEmp.Id = vm.Id;
            existEmp.Name = vm.Name;
            existEmp.JobId = vm.JobId;
           
            

            

            
            
            _context.Employees.Update(existEmp);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));

        }

        public async Task<IActionResult> Delete(int id)
        {
            var employee = await _context.Employees.FindAsync(id); 
            if(employee is null)
            {
                return NotFound();
            }

            _context.Employees.Remove(employee);
            _context.SaveChanges();

            string path = Path.Combine(_folderPath, employee.ImagePath);
            FileHelper.FileDelete(path);
            return RedirectToAction("Index");
            


        }

        



        public async Task _sendJobsWithViewBag()
        {
            var jobs = await _context.Jobs.Select(x => new SelectListItem
            {
                Value = x.ToString(),
                Text = x.Name
            }).ToListAsync();

            ViewBag.Jobs = jobs;
        }
    }
}
