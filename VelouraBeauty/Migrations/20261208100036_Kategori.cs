using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VelouraBeauty.Migrations
{
    /// <inheritdoc />
    public partial class Kategori : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Kategori",
                table: "MakeupProducts",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Kategori",
                table: "MakeupProducts");
        }
    }
}
