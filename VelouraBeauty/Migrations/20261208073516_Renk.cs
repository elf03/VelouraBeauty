using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VelouraBeauty.Migrations
{
    /// <inheritdoc />
    public partial class Renk : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Renk",
                table: "MakeupProducts",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Renk",
                table: "MakeupProducts");
        }
    }
}
