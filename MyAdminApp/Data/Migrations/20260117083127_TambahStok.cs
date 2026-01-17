using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MyAdminApp.Data.Migrations
{
    /// <inheritdoc />
    public partial class TambahStok : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Stock",
                table: "Barang",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Stock",
                table: "Barang");
        }
    }
}
