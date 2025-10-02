using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProjetoAluguel.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddPropertyTypeToProperty : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "PropertyType",
                table: "Properties",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PropertyType",
                table: "Properties");
        }
    }
}
