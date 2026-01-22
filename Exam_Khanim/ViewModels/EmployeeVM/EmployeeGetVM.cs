using System.ComponentModel.DataAnnotations;
using Exam_Khanim.Models;

namespace Exam_Khanim.ViewModels.EmployeeVM
{
    public class EmployeeGetVM
    {
        [Required]
        public int Id { get; set; }
        [Required,MaxLength(256)]
        public string Name { get; set; } = string.Empty;

        [Required, MaxLength(256)]
        public string ImageUrl { get; set; } = string.Empty;

        [Required]
        public string BranchName { get; set; } = string.Empty;
    }
}
