using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VinoModel.Migrations
{
    /// <inheritdoc />
    public partial class ListArticleInCommandeClient : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CommandesClients_Articles_ArticleId",
                table: "CommandesClients");

            migrationBuilder.DropIndex(
                name: "IX_CommandesClients_ArticleId",
                table: "CommandesClients");

            migrationBuilder.DropColumn(
                name: "ArticleId",
                table: "CommandesClients");

            migrationBuilder.CreateTable(
                name: "ArticleCommandeClient",
                columns: table => new
                {
                    ArticlesId = table.Column<int>(type: "integer", nullable: false),
                    CommandesClientId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ArticleCommandeClient", x => new { x.ArticlesId, x.CommandesClientId });
                    table.ForeignKey(
                        name: "FK_ArticleCommandeClient_Articles_ArticlesId",
                        column: x => x.ArticlesId,
                        principalTable: "Articles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ArticleCommandeClient_CommandesClients_CommandesClientId",
                        column: x => x.CommandesClientId,
                        principalTable: "CommandesClients",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ArticleCommandeClient_CommandesClientId",
                table: "ArticleCommandeClient",
                column: "CommandesClientId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ArticleCommandeClient");

            migrationBuilder.AddColumn<int>(
                name: "ArticleId",
                table: "CommandesClients",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_CommandesClients_ArticleId",
                table: "CommandesClients",
                column: "ArticleId");

            migrationBuilder.AddForeignKey(
                name: "FK_CommandesClients_Articles_ArticleId",
                table: "CommandesClients",
                column: "ArticleId",
                principalTable: "Articles",
                principalColumn: "Id");
        }
    }
}
