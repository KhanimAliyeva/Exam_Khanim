using Exam_Khanim.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Exam_Khanim.Configurations
{
    public class EmployeeConfiguration : IEntityTypeConfiguration<Employee>
    {
        public void Configure(EntityTypeBuilder<Employee> builder)
        {
            builder.Property(x => x.Name).IsRequired().HasMaxLength(256);
            builder.Property(x => x.ImageUrl).IsRequired().HasMaxLength(256);
            builder.Property(x => x.Id).IsRequired();

            builder.HasOne(x => x.Branch).WithMany(x => x.Employees)
                .HasForeignKey(x => x.BranchId)
                .HasPrincipalKey(x => x.Id)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
