using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VinoModel.Migrations
{
    /// <inheritdoc />
    public partial class relationFix : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Client_Utilisateurs_Id",
                table: "Client");

            migrationBuilder.DropForeignKey(
                name: "FK_CommandesClients_Client_ClientId",
                table: "CommandesClients");

            migrationBuilder.DropForeignKey(
                name: "FK_PanierDetails_Client_ClientId",
                table: "PanierDetails");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Client",
                table: "Client");

            migrationBuilder.RenameTable(
                name: "Client",
                newName: "Clients");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Clients",
                table: "Clients",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Clients_Utilisateurs_Id",
                table: "Clients",
                column: "Id",
                principalTable: "Utilisateurs",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_CommandesClients_Clients_ClientId",
                table: "CommandesClients",
                column: "ClientId",
                principalTable: "Clients",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PanierDetails_Clients_ClientId",
                table: "PanierDetails",
                column: "ClientId",
                principalTable: "Clients",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Clients_Utilisateurs_Id",
                table: "Clients");

            migrationBuilder.DropForeignKey(
                name: "FK_CommandesClients_Clients_ClientId",
                table: "CommandesClients");

            migrationBuilder.DropForeignKey(
                name: "FK_PanierDetails_Clients_ClientId",
                table: "PanierDetails");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Clients",
                table: "Clients");

            migrationBuilder.RenameTable(
                name: "Clients",
                newName: "Client");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Client",
                table: "Client",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Client_Utilisateurs_Id",
                table: "Client",
                column: "Id",
                principalTable: "Utilisateurs",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_CommandesClients_Client_ClientId",
                table: "CommandesClients",
                column: "ClientId",
                principalTable: "Client",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PanierDetails_Client_ClientId",
                table: "PanierDetails",
                column: "ClientId",
                principalTable: "Client",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
