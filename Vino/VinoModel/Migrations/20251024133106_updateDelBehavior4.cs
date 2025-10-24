using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VinoModel.Migrations
{
    /// <inheritdoc />
    public partial class updateDelBehavior4 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Articles_FamillesArticles_FamilleArticleId",
                table: "Articles");

            migrationBuilder.DropForeignKey(
                name: "FK_Articles_Fournisseurs_FournisseurId",
                table: "Articles");

            migrationBuilder.DropForeignKey(
                name: "FK_CommandeClientDetails_Articles_ArticleId",
                table: "CommandeClientDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_CommandeFournisseurDetails_Articles_ArticleId",
                table: "CommandeFournisseurDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_CommandesClients_Client_ClientId",
                table: "CommandesClients");

            migrationBuilder.DropForeignKey(
                name: "FK_CommandesFournisseurs_Fournisseurs_FournisseurId",
                table: "CommandesFournisseurs");

            migrationBuilder.DropForeignKey(
                name: "FK_InventaireDetails_Articles_ArticleId",
                table: "InventaireDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_PanierDetails_Articles_ArticleId",
                table: "PanierDetails");

            migrationBuilder.AddForeignKey(
                name: "FK_Articles_FamillesArticles_FamilleArticleId",
                table: "Articles",
                column: "FamilleArticleId",
                principalTable: "FamillesArticles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Articles_Fournisseurs_FournisseurId",
                table: "Articles",
                column: "FournisseurId",
                principalTable: "Fournisseurs",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_CommandeClientDetails_Articles_ArticleId",
                table: "CommandeClientDetails",
                column: "ArticleId",
                principalTable: "Articles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_CommandeFournisseurDetails_Articles_ArticleId",
                table: "CommandeFournisseurDetails",
                column: "ArticleId",
                principalTable: "Articles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_CommandesClients_Client_ClientId",
                table: "CommandesClients",
                column: "ClientId",
                principalTable: "Client",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_CommandesFournisseurs_Fournisseurs_FournisseurId",
                table: "CommandesFournisseurs",
                column: "FournisseurId",
                principalTable: "Fournisseurs",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_InventaireDetails_Articles_ArticleId",
                table: "InventaireDetails",
                column: "ArticleId",
                principalTable: "Articles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PanierDetails_Articles_ArticleId",
                table: "PanierDetails",
                column: "ArticleId",
                principalTable: "Articles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Articles_FamillesArticles_FamilleArticleId",
                table: "Articles");

            migrationBuilder.DropForeignKey(
                name: "FK_Articles_Fournisseurs_FournisseurId",
                table: "Articles");

            migrationBuilder.DropForeignKey(
                name: "FK_CommandeClientDetails_Articles_ArticleId",
                table: "CommandeClientDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_CommandeFournisseurDetails_Articles_ArticleId",
                table: "CommandeFournisseurDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_CommandesClients_Client_ClientId",
                table: "CommandesClients");

            migrationBuilder.DropForeignKey(
                name: "FK_CommandesFournisseurs_Fournisseurs_FournisseurId",
                table: "CommandesFournisseurs");

            migrationBuilder.DropForeignKey(
                name: "FK_InventaireDetails_Articles_ArticleId",
                table: "InventaireDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_PanierDetails_Articles_ArticleId",
                table: "PanierDetails");

            migrationBuilder.AddForeignKey(
                name: "FK_Articles_FamillesArticles_FamilleArticleId",
                table: "Articles",
                column: "FamilleArticleId",
                principalTable: "FamillesArticles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Articles_Fournisseurs_FournisseurId",
                table: "Articles",
                column: "FournisseurId",
                principalTable: "Fournisseurs",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_CommandeClientDetails_Articles_ArticleId",
                table: "CommandeClientDetails",
                column: "ArticleId",
                principalTable: "Articles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_CommandeFournisseurDetails_Articles_ArticleId",
                table: "CommandeFournisseurDetails",
                column: "ArticleId",
                principalTable: "Articles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_CommandesClients_Client_ClientId",
                table: "CommandesClients",
                column: "ClientId",
                principalTable: "Client",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_CommandesFournisseurs_Fournisseurs_FournisseurId",
                table: "CommandesFournisseurs",
                column: "FournisseurId",
                principalTable: "Fournisseurs",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_InventaireDetails_Articles_ArticleId",
                table: "InventaireDetails",
                column: "ArticleId",
                principalTable: "Articles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_PanierDetails_Articles_ArticleId",
                table: "PanierDetails",
                column: "ArticleId",
                principalTable: "Articles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
