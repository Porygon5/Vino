using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VinoModel.Migrations
{
    /// <inheritdoc />
    public partial class ajoutgroupecarton : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Prix",
                table: "commandes_clients_details");

            migrationBuilder.AddColumn<bool>(
                name: "Carton",
                table: "commandes_clients_details",
                type: "boolean",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Carton",
                table: "commandes_clients_details");

            migrationBuilder.AddColumn<decimal>(
                name: "Prix",
                table: "commandes_clients_details",
                type: "numeric",
                nullable: false,
                defaultValue: 0m);
        }
    }
}
