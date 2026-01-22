using Exam_Khanim.Models.Common;

namespace Exam_Khanim.Models
{
    public class Employee:BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public Branch? Branch { get; set; }
        public int BranchId { get; set; }
    }
}
