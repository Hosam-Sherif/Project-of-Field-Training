using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Project_of_Field_Training.Migrations
{
    /// <inheritdoc />
    public partial class unv_ID : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "University_Id",
                table: "Students",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "University_Id",
                table: "Students");
        }
    }
}
