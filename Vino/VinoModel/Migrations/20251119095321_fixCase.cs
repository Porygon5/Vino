using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VinoModel.Migrations
{
    /// <inheritdoc />
    public partial class fixCase : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Clients_Utilisateurs_Id",
                table: "Clients");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Utilisateurs",
                table: "Utilisateurs");

            migrationBuilder.RenameTable(
                name: "Utilisateurs",
                newName: "utilisateurs");

            migrationBuilder.AddPrimaryKey(
                name: "PK_utilisateurs",
                table: "utilisateurs",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Clients_utilisateurs_Id",
                table: "Clients",
                column: "Id",
                principalTable: "utilisateurs",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Clients_utilisateurs_Id",
                table: "Clients");

            migrationBuilder.DropPrimaryKey(
                name: "PK_utilisateurs",
                table: "utilisateurs");

            migrationBuilder.RenameTable(
                name: "utilisateurs",
                newName: "Utilisateurs");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Utilisateurs",
                table: "Utilisateurs",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Clients_Utilisateurs_Id",
                table: "Clients",
                column: "Id",
                principalTable: "Utilisateurs",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
