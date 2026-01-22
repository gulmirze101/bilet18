using System.Reflection.Metadata.Ecma335;
using System.Threading.Tasks;
using bilet18.Contexts;
using bilet18.Helpers;
using bilet18.Models;
using bilet18.ViewModels.EmployeeViewModels;
using bilet18.ViewModels.JobViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace bilet18.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class JobController(AppDbContext _context) : Controller
    {
        public async Task<IActionResult> Index()
        {
            var jobs = await _context.Jobs.Select(x => new JobGetVM
            {
                Name = x.Name,
                Id = x.Id
            }).ToListAsync();
            return View(jobs);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateAsync(JobCreateVM vm)
        {
            if (!ModelState.IsValid)
            {
                return View(vm);
            }
            Job job = new()
            {
                Name = vm.Name
            };

            await _context.Jobs.AddAsync(job);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> UpdateAsync(int id)

        {
            var existingJob = await _context.Jobs.FindAsync(id);
            if (existingJob is null)
            {
                return BadRequest();
            }

            JobUpdateVM vm = new()
            {
                Id = existingJob.Id,
               
                Name = existingJob.Name,
             

            };


           
            return View(vm);
        }
        [HttpPost]
        public async Task<IActionResult> UpdateAsync(JobUpdateVM vm)
        {
            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            var existJob = await _context.Jobs.FindAsync(vm.Id);

            if (existJob is null)
                return NotFound();

            
            existJob.Name = vm.Name;

            _context.Jobs.Update(existJob);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var job = await _context.Jobs.FindAsync(id);
            if (job is null)
            {
                return NotFound();
            }

            _context.Jobs.Remove(job);
            _context.SaveChanges();

       
            return RedirectToAction("Index");



        }
    }
}
