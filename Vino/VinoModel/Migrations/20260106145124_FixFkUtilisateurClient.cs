using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VinoModel.Migrations
{
    /// <inheritdoc />
    public partial class FixFkUtilisateurClient : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AdresseLivraison",
                table: "commandes_clients",
                type: "text",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AdresseLivraison",
                table: "commandes_clients");
        }
    }
}
