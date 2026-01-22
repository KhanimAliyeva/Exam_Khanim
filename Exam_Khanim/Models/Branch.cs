using Exam_Khanim.Models.Common;

namespace Exam_Khanim.Models
{
    public class Branch:BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public ICollection<Employee> Employees { get; set; } = [];
    }
}
