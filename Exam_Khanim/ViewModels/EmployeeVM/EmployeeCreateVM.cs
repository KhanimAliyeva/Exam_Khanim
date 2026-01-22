using System.ComponentModel.DataAnnotations;

namespace Exam_Khanim.ViewModels.EmployeeVM
{
    public class EmployeeCreateVM
    {
 
        [Required, MaxLength(256)]
        public string Name { get; set; } = string.Empty;

        [Required]
        public  IFormFile ImageFile { get; set; } 

        [Required]
        public int BranchId { get; set; } 
    }
}
