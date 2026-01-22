using Exam_Khanim.Context;
using Exam_Khanim.Helpers;
using Exam_Khanim.Models;
using Exam_Khanim.ViewModels.EmployeeVM;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Exam_Khanim.Areas.Admin.Controllers
{
    [Area("Admin")]
    //[Authorize(Roles = "Admin")]

    public class EmployeeController(AppDbContext _context, IWebHostEnvironment _environment) : Controller
    {
        public IActionResult Index()
        {
            var employees = _context.Employees.Select(x => new EmployeeGetVM
            {
                Id=x.Id,
                Name = x.Name,
                BranchName = x.Branch.Name,
                ImageUrl = x.ImageUrl
            }).ToList();
            return View(employees);
        }

        public IActionResult Create()
        {
            SendBranchesWithViewBag();
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateAsync(EmployeeCreateVM vm)
        {
            SendBranchesWithViewBag();
            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            var existBranch = _context.Branches.Any(x => x.Id == vm.BranchId);
            if (!existBranch)
            {
                ModelState.AddModelError("BranchId", "Invalid Branch");
                return View(vm);
            }

            if (vm.ImageFile is not null)
            {
                if (!vm.ImageFile.CheckSize(2))
                {
                    ModelState.AddModelError("ImageFile", "Image size must be less than 2mb");
                    return View(vm);
                }
                if (!vm.ImageFile.CheckType("image"))
                {
                    ModelState.AddModelError("ImageFile", "Image must be in image format");
                    return View(vm);
                }

            }
            string folderPath = Path.Combine(_environment.WebRootPath, "assets", "images");
            string imageUrl = vm.ImageFile!.SaveFile(folderPath);

            Employee employee = new()
            {
                Name = vm.Name,
                BranchId = vm.BranchId,
                ImageUrl = imageUrl
            };

            await _context.Employees.AddAsync(employee);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");

        }

        public async Task<IActionResult> DeleteAsync(int id)
        {
            var existEmployee = _context.Employees.Find(id);
            if (existEmployee is null)
            {
                return NotFound();
            }

            _context.Employees.Remove(existEmployee);
            await _context.SaveChangesAsync();

            string folderPath = Path.Combine(_environment.WebRootPath, "assets", "images");
            string imagePath = Path.Combine(folderPath, existEmployee.ImageUrl);
            if (System.IO.File.Exists(imagePath))
                System.IO.File.Delete(imagePath);



            return RedirectToAction("Index");

        }

        public IActionResult Update(int id)
        {
            SendBranchesWithViewBag();

            var existEmployee = _context.Employees.Find(id);
            if (existEmployee is null)
            {
                return NotFound();
            }

            EmployeeUpdateVM vm = new()
            {
                Id=existEmployee.Id,
                Name = existEmployee.Name,
                BranchId = existEmployee.BranchId,
            };
            return View(vm);

        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Update(EmployeeUpdateVM vm)
        {
            SendBranchesWithViewBag();
            if (!ModelState.IsValid)
            {
                return View(vm);
            }
            var existEmployee = _context.Employees.Find(vm.Id);
            if (existEmployee is null)
            {
                return NotFound();
            }
            var existBranch = _context.Branches.Any(x => x.Id == vm.BranchId);
            if (!existBranch)
            {
                ModelState.AddModelError("BranchId", "Invalid Branch");
                return View(vm);
            }

            if (vm.ImageFile is not null)
            {
                if (!vm.ImageFile.CheckSize(2))
                {
                    ModelState.AddModelError("ImageFile", "Image size must be less than 2mb");
                    return View(vm);
                }
                if (!vm.ImageFile.CheckType("image"))
                {
                    ModelState.AddModelError("ImageFile", "Image must be in image format");
                    return View(vm);
                }


                string folderPath = Path.Combine(_environment.WebRootPath, "assets", "images");
                string newImagePath = vm.ImageFile.SaveFile(folderPath);
                string oldImagePath = Path.Combine(folderPath, existEmployee.ImageUrl);
                if (System.IO.File.Exists(oldImagePath))
                    System.IO.File.Delete(oldImagePath);

                existEmployee.ImageUrl = newImagePath;
            }
            existEmployee.Name = vm.Name;
            existEmployee.BranchId = vm.BranchId;

            return RedirectToAction("Index");



        }


        private void SendBranchesWithViewBag()
        {
            var branches = _context.Branches.Select(x => new SelectListItem
            {
                Text = x.Name,
                Value = x.Id.ToString()
            }).ToList();
            ViewBag.Branches = branches;
        }
    }
}
