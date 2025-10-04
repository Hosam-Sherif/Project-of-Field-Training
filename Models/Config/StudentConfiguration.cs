using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Project_of_Field_Training.Models.Config
{
    public class StudentConfiguration : IEntityTypeConfiguration<Student>
    {
        public void Configure(EntityTypeBuilder<Student> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Name).HasColumnType("NVARCHAR(MAX)");

            builder.Property(x => x.Address).HasColumnType("NVARCHAR(MAX)");

            builder.HasOne(x => x.department)
                .WithMany(d => d.students)
                .HasForeignKey(x => x.Dept_Id);

            //builder.HasOne(x => x.faculty)
            //    .WithMany(f => f.Students)
            //    .HasForeignKey(x => x.Faculty_Id)
            //    .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
