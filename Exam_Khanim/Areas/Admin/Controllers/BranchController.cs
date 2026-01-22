using System.Threading.Tasks;
using Exam_Khanim.Context;
using Exam_Khanim.Models;
using Exam_Khanim.ViewModels.BranchVM;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Exam_Khanim.Areas.Admin.Controllers
{
    [Area("Admin")]
    //[Authorize(Roles = "Admin")]


    public class BranchController(AppDbContext _context) : Controller
    {
        public IActionResult Index()
        {
            var branches = _context.Branches.Select(x => new BranchGetVM
            {
                Id=x.Id,
                Name=x.Name
            }).ToList();

            return View(branches);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateAsync(BranchCreateVM vm)
        {
            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            Branch branch = new()
            {
                Name = vm.Name,
            };

            await _context.Branches.AddAsync(branch);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> DeleteAsync(int id)
        {
            var existBranch = _context.Branches.Find(id);
            if(existBranch is null)
            {
                return NotFound();
            }

            _context.Branches.Remove(existBranch);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));

        }

        public IActionResult Update(int id)
        {
            var existBranch = _context.Branches.Find(id);
            if (existBranch is null)
            {
                return NotFound();
            }
            BranchUpdateVM vm = new()
            {
                Name = existBranch.Name,
                Id = existBranch.Id
            };

            return View(vm);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(BranchUpdateVM vm)
        {
            if (!ModelState.IsValid)
            {
                return View(vm);
            }
            var existBranch = _context.Branches.Find(vm.Id);
            if (existBranch is null)
            {
                return NotFound();
            }

            existBranch.Name = vm.Name;

            _context.Branches.Update(existBranch);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));

        }
    }
}
