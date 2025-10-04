using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Project_of_Field_Training.Models.Config
{
    public class AdministrationConfiguration : IEntityTypeConfiguration<Administration>
    {
        public void Configure(EntityTypeBuilder<Administration> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Name).HasColumnType("NVARCHAR(MAX)");

            builder.HasOne(x => x.faculty)
                .WithMany(x => x.administrations)
                .HasForeignKey(x => x.Faculty_Id);
        }
    }
}
