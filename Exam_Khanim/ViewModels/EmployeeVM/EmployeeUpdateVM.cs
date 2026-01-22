using System.ComponentModel.DataAnnotations;

namespace Exam_Khanim.ViewModels.EmployeeVM
{
    public class EmployeeUpdateVM
    {
        [Required]
        public int Id { get; set; }

        [Required, MaxLength(256)]
        public string Name { get; set; } = string.Empty;

        
        public  IFormFile? ImageFile { get; set; }

        [Required]
        public int BranchId { get; set; }
    }
}
