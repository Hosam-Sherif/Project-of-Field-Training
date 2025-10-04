using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Reflection.Emit;

namespace Project_of_Field_Training.Models.Config
{
    public class AdminStudentNoteConfiguration : IEntityTypeConfiguration<AdminStudentNote>
    {
        public void Configure(EntityTypeBuilder<AdminStudentNote> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Notes).HasColumnType("NVARCHAR(MAX)");

            builder.HasOne(asn => asn.administration)
                .WithMany(a => a.adminStudentNotes)
                .HasForeignKey(asn => asn.Administration_Id)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(asn => asn.student)
                .WithMany(s => s.adminStudentNotes)
                .HasForeignKey(asn => asn.Student_Id)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
