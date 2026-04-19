using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace organizadorfinanceiro.Migrations
{
    /// <inheritdoc />
    public partial class VersaoFinalComSalario : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Tipo",
                table: "Gastos",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Tipo",
                table: "Gastos");
        }
    }
}
