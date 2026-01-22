using System.Diagnostics;
using Exam_Khanim.Context;
using Exam_Khanim.Models;
using Exam_Khanim.ViewModels.EmployeeVM;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Exam_Khanim.Controllers
{
    public class HomeController(AppDbContext _context): Controller
    {
       
        public IActionResult Index()
        {
            var employees = _context.Employees.Select(x => new EmployeeGetVM
            {
                Name = x.Name,
                BranchName = x.Branch.Name,
                ImageUrl = x.ImageUrl
            }).ToList();
            return View(employees);
        }

      
    }
}
