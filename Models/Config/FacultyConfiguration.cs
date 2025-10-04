using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace Project_of_Field_Training.Models.Config
{
    public class FacultyConfiguration : IEntityTypeConfiguration<Faculty>
    {
        public void Configure(EntityTypeBuilder<Faculty> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(x => x.Name).HasColumnType("NVARCHAR(MAX)");
        }
    }
}
