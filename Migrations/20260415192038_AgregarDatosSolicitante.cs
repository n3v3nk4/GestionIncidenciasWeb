using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GestionIncidenciasWeb.Migrations
{
    /// <inheritdoc />
    public partial class AgregarDatosSolicitante : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CorreoSolicitante",
                table: "Tickets",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NombreSolicitante",
                table: "Tickets",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CorreoSolicitante",
                table: "Tickets");

            migrationBuilder.DropColumn(
                name: "NombreSolicitante",
                table: "Tickets");
        }
    }
}
