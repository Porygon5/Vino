using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VinoModel.Migrations
{
    /// <inheritdoc />
    public partial class changerNormeNommagePG : Migration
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
                name: "FK_Clients_utilisateurs_Id",
                table: "Clients");

            migrationBuilder.DropForeignKey(
                name: "FK_CommandeClientDetails_Articles_ArticleId",
                table: "CommandeClientDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_CommandeClientDetails_CommandesClients_CommandeClientId",
                table: "CommandeClientDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_CommandeFournisseurDetails_Articles_ArticleId",
                table: "CommandeFournisseurDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_CommandeFournisseurDetails_CommandesFournisseurs_CommandeFo~",
                table: "CommandeFournisseurDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_CommandesClients_Clients_ClientId",
                table: "CommandesClients");

            migrationBuilder.DropForeignKey(
                name: "FK_CommandesFournisseurs_Fournisseurs_FournisseurId",
                table: "CommandesFournisseurs");

            migrationBuilder.DropForeignKey(
                name: "FK_InventaireDetails_Articles_ArticleId",
                table: "InventaireDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_InventaireDetails_Inventaires_InventaireId",
                table: "InventaireDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_PanierDetails_Articles_ArticleId",
                table: "PanierDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_PanierDetails_Clients_ClientId",
                table: "PanierDetails");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Inventaires",
                table: "Inventaires");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Fournisseurs",
                table: "Fournisseurs");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Clients",
                table: "Clients");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Articles",
                table: "Articles");

            migrationBuilder.DropPrimaryKey(
                name: "PK_PanierDetails",
                table: "PanierDetails");

            migrationBuilder.DropPrimaryKey(
                name: "PK_InventaireDetails",
                table: "InventaireDetails");

            migrationBuilder.DropPrimaryKey(
                name: "PK_FamillesArticles",
                table: "FamillesArticles");

            migrationBuilder.DropPrimaryKey(
                name: "PK_CommandesFournisseurs",
                table: "CommandesFournisseurs");

            migrationBuilder.DropPrimaryKey(
                name: "PK_CommandesClients",
                table: "CommandesClients");

            migrationBuilder.DropPrimaryKey(
                name: "PK_CommandeFournisseurDetails",
                table: "CommandeFournisseurDetails");

            migrationBuilder.DropPrimaryKey(
                name: "PK_CommandeClientDetails",
                table: "CommandeClientDetails");

            migrationBuilder.RenameTable(
                name: "Inventaires",
                newName: "inventaires");

            migrationBuilder.RenameTable(
                name: "Fournisseurs",
                newName: "fournisseurs");

            migrationBuilder.RenameTable(
                name: "Clients",
                newName: "clients");

            migrationBuilder.RenameTable(
                name: "Articles",
                newName: "articles");

            migrationBuilder.RenameTable(
                name: "PanierDetails",
                newName: "paniers_details");

            migrationBuilder.RenameTable(
                name: "InventaireDetails",
                newName: "inventaires_details");

            migrationBuilder.RenameTable(
                name: "FamillesArticles",
                newName: "familles_articles");

            migrationBuilder.RenameTable(
                name: "CommandesFournisseurs",
                newName: "commandes_fournisseurs");

            migrationBuilder.RenameTable(
                name: "CommandesClients",
                newName: "commandes_clients");

            migrationBuilder.RenameTable(
                name: "CommandeFournisseurDetails",
                newName: "commandes_fournisseurs_details");

            migrationBuilder.RenameTable(
                name: "CommandeClientDetails",
                newName: "commandes_clients_details");

            migrationBuilder.RenameIndex(
                name: "IX_Articles_FournisseurId",
                table: "articles",
                newName: "IX_articles_FournisseurId");

            migrationBuilder.RenameIndex(
                name: "IX_Articles_FamilleArticleId",
                table: "articles",
                newName: "IX_articles_FamilleArticleId");

            migrationBuilder.RenameIndex(
                name: "IX_PanierDetails_ClientId",
                table: "paniers_details",
                newName: "IX_paniers_details_ClientId");

            migrationBuilder.RenameIndex(
                name: "IX_PanierDetails_ArticleId",
                table: "paniers_details",
                newName: "IX_paniers_details_ArticleId");

            migrationBuilder.RenameIndex(
                name: "IX_InventaireDetails_InventaireId",
                table: "inventaires_details",
                newName: "IX_inventaires_details_InventaireId");

            migrationBuilder.RenameIndex(
                name: "IX_InventaireDetails_ArticleId",
                table: "inventaires_details",
                newName: "IX_inventaires_details_ArticleId");

            migrationBuilder.RenameIndex(
                name: "IX_CommandesFournisseurs_FournisseurId",
                table: "commandes_fournisseurs",
                newName: "IX_commandes_fournisseurs_FournisseurId");

            migrationBuilder.RenameIndex(
                name: "IX_CommandesClients_ClientId",
                table: "commandes_clients",
                newName: "IX_commandes_clients_ClientId");

            migrationBuilder.RenameIndex(
                name: "IX_CommandeFournisseurDetails_CommandeFournisseurId",
                table: "commandes_fournisseurs_details",
                newName: "IX_commandes_fournisseurs_details_CommandeFournisseurId");

            migrationBuilder.RenameIndex(
                name: "IX_CommandeFournisseurDetails_ArticleId",
                table: "commandes_fournisseurs_details",
                newName: "IX_commandes_fournisseurs_details_ArticleId");

            migrationBuilder.RenameIndex(
                name: "IX_CommandeClientDetails_CommandeClientId",
                table: "commandes_clients_details",
                newName: "IX_commandes_clients_details_CommandeClientId");

            migrationBuilder.RenameIndex(
                name: "IX_CommandeClientDetails_ArticleId",
                table: "commandes_clients_details",
                newName: "IX_commandes_clients_details_ArticleId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_inventaires",
                table: "inventaires",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_fournisseurs",
                table: "fournisseurs",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_clients",
                table: "clients",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_articles",
                table: "articles",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_paniers_details",
                table: "paniers_details",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_inventaires_details",
                table: "inventaires_details",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_familles_articles",
                table: "familles_articles",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_commandes_fournisseurs",
                table: "commandes_fournisseurs",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_commandes_clients",
                table: "commandes_clients",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_commandes_fournisseurs_details",
                table: "commandes_fournisseurs_details",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_commandes_clients_details",
                table: "commandes_clients_details",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_articles_familles_articles_FamilleArticleId",
                table: "articles",
                column: "FamilleArticleId",
                principalTable: "familles_articles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_articles_fournisseurs_FournisseurId",
                table: "articles",
                column: "FournisseurId",
                principalTable: "fournisseurs",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_clients_utilisateurs_Id",
                table: "clients",
                column: "Id",
                principalTable: "utilisateurs",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_commandes_clients_clients_ClientId",
                table: "commandes_clients",
                column: "ClientId",
                principalTable: "clients",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_commandes_clients_details_articles_ArticleId",
                table: "commandes_clients_details",
                column: "ArticleId",
                principalTable: "articles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_commandes_clients_details_commandes_clients_CommandeClientId",
                table: "commandes_clients_details",
                column: "CommandeClientId",
                principalTable: "commandes_clients",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_commandes_fournisseurs_fournisseurs_FournisseurId",
                table: "commandes_fournisseurs",
                column: "FournisseurId",
                principalTable: "fournisseurs",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_commandes_fournisseurs_details_articles_ArticleId",
                table: "commandes_fournisseurs_details",
                column: "ArticleId",
                principalTable: "articles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_commandes_fournisseurs_details_commandes_fournisseurs_Comma~",
                table: "commandes_fournisseurs_details",
                column: "CommandeFournisseurId",
                principalTable: "commandes_fournisseurs",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_inventaires_details_articles_ArticleId",
                table: "inventaires_details",
                column: "ArticleId",
                principalTable: "articles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_inventaires_details_inventaires_InventaireId",
                table: "inventaires_details",
                column: "InventaireId",
                principalTable: "inventaires",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_paniers_details_articles_ArticleId",
                table: "paniers_details",
                column: "ArticleId",
                principalTable: "articles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_paniers_details_clients_ClientId",
                table: "paniers_details",
                column: "ClientId",
                principalTable: "clients",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_articles_familles_articles_FamilleArticleId",
                table: "articles");

            migrationBuilder.DropForeignKey(
                name: "FK_articles_fournisseurs_FournisseurId",
                table: "articles");

            migrationBuilder.DropForeignKey(
                name: "FK_clients_utilisateurs_Id",
                table: "clients");

            migrationBuilder.DropForeignKey(
                name: "FK_commandes_clients_clients_ClientId",
                table: "commandes_clients");

            migrationBuilder.DropForeignKey(
                name: "FK_commandes_clients_details_articles_ArticleId",
                table: "commandes_clients_details");

            migrationBuilder.DropForeignKey(
                name: "FK_commandes_clients_details_commandes_clients_CommandeClientId",
                table: "commandes_clients_details");

            migrationBuilder.DropForeignKey(
                name: "FK_commandes_fournisseurs_fournisseurs_FournisseurId",
                table: "commandes_fournisseurs");

            migrationBuilder.DropForeignKey(
                name: "FK_commandes_fournisseurs_details_articles_ArticleId",
                table: "commandes_fournisseurs_details");

            migrationBuilder.DropForeignKey(
                name: "FK_commandes_fournisseurs_details_commandes_fournisseurs_Comma~",
                table: "commandes_fournisseurs_details");

            migrationBuilder.DropForeignKey(
                name: "FK_inventaires_details_articles_ArticleId",
                table: "inventaires_details");

            migrationBuilder.DropForeignKey(
                name: "FK_inventaires_details_inventaires_InventaireId",
                table: "inventaires_details");

            migrationBuilder.DropForeignKey(
                name: "FK_paniers_details_articles_ArticleId",
                table: "paniers_details");

            migrationBuilder.DropForeignKey(
                name: "FK_paniers_details_clients_ClientId",
                table: "paniers_details");

            migrationBuilder.DropPrimaryKey(
                name: "PK_inventaires",
                table: "inventaires");

            migrationBuilder.DropPrimaryKey(
                name: "PK_fournisseurs",
                table: "fournisseurs");

            migrationBuilder.DropPrimaryKey(
                name: "PK_clients",
                table: "clients");

            migrationBuilder.DropPrimaryKey(
                name: "PK_articles",
                table: "articles");

            migrationBuilder.DropPrimaryKey(
                name: "PK_paniers_details",
                table: "paniers_details");

            migrationBuilder.DropPrimaryKey(
                name: "PK_inventaires_details",
                table: "inventaires_details");

            migrationBuilder.DropPrimaryKey(
                name: "PK_familles_articles",
                table: "familles_articles");

            migrationBuilder.DropPrimaryKey(
                name: "PK_commandes_fournisseurs_details",
                table: "commandes_fournisseurs_details");

            migrationBuilder.DropPrimaryKey(
                name: "PK_commandes_fournisseurs",
                table: "commandes_fournisseurs");

            migrationBuilder.DropPrimaryKey(
                name: "PK_commandes_clients_details",
                table: "commandes_clients_details");

            migrationBuilder.DropPrimaryKey(
                name: "PK_commandes_clients",
                table: "commandes_clients");

            migrationBuilder.RenameTable(
                name: "inventaires",
                newName: "Inventaires");

            migrationBuilder.RenameTable(
                name: "fournisseurs",
                newName: "Fournisseurs");

            migrationBuilder.RenameTable(
                name: "clients",
                newName: "Clients");

            migrationBuilder.RenameTable(
                name: "articles",
                newName: "Articles");

            migrationBuilder.RenameTable(
                name: "paniers_details",
                newName: "PanierDetails");

            migrationBuilder.RenameTable(
                name: "inventaires_details",
                newName: "InventaireDetails");

            migrationBuilder.RenameTable(
                name: "familles_articles",
                newName: "FamillesArticles");

            migrationBuilder.RenameTable(
                name: "commandes_fournisseurs_details",
                newName: "CommandeFournisseurDetails");

            migrationBuilder.RenameTable(
                name: "commandes_fournisseurs",
                newName: "CommandesFournisseurs");

            migrationBuilder.RenameTable(
                name: "commandes_clients_details",
                newName: "CommandeClientDetails");

            migrationBuilder.RenameTable(
                name: "commandes_clients",
                newName: "CommandesClients");

            migrationBuilder.RenameIndex(
                name: "IX_articles_FournisseurId",
                table: "Articles",
                newName: "IX_Articles_FournisseurId");

            migrationBuilder.RenameIndex(
                name: "IX_articles_FamilleArticleId",
                table: "Articles",
                newName: "IX_Articles_FamilleArticleId");

            migrationBuilder.RenameIndex(
                name: "IX_paniers_details_ClientId",
                table: "PanierDetails",
                newName: "IX_PanierDetails_ClientId");

            migrationBuilder.RenameIndex(
                name: "IX_paniers_details_ArticleId",
                table: "PanierDetails",
                newName: "IX_PanierDetails_ArticleId");

            migrationBuilder.RenameIndex(
                name: "IX_inventaires_details_InventaireId",
                table: "InventaireDetails",
                newName: "IX_InventaireDetails_InventaireId");

            migrationBuilder.RenameIndex(
                name: "IX_inventaires_details_ArticleId",
                table: "InventaireDetails",
                newName: "IX_InventaireDetails_ArticleId");

            migrationBuilder.RenameIndex(
                name: "IX_commandes_fournisseurs_details_CommandeFournisseurId",
                table: "CommandeFournisseurDetails",
                newName: "IX_CommandeFournisseurDetails_CommandeFournisseurId");

            migrationBuilder.RenameIndex(
                name: "IX_commandes_fournisseurs_details_ArticleId",
                table: "CommandeFournisseurDetails",
                newName: "IX_CommandeFournisseurDetails_ArticleId");

            migrationBuilder.RenameIndex(
                name: "IX_commandes_fournisseurs_FournisseurId",
                table: "CommandesFournisseurs",
                newName: "IX_CommandesFournisseurs_FournisseurId");

            migrationBuilder.RenameIndex(
                name: "IX_commandes_clients_details_CommandeClientId",
                table: "CommandeClientDetails",
                newName: "IX_CommandeClientDetails_CommandeClientId");

            migrationBuilder.RenameIndex(
                name: "IX_commandes_clients_details_ArticleId",
                table: "CommandeClientDetails",
                newName: "IX_CommandeClientDetails_ArticleId");

            migrationBuilder.RenameIndex(
                name: "IX_commandes_clients_ClientId",
                table: "CommandesClients",
                newName: "IX_CommandesClients_ClientId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Inventaires",
                table: "Inventaires",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Fournisseurs",
                table: "Fournisseurs",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Clients",
                table: "Clients",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Articles",
                table: "Articles",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_PanierDetails",
                table: "PanierDetails",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_InventaireDetails",
                table: "InventaireDetails",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_FamillesArticles",
                table: "FamillesArticles",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_CommandeFournisseurDetails",
                table: "CommandeFournisseurDetails",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_CommandesFournisseurs",
                table: "CommandesFournisseurs",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_CommandeClientDetails",
                table: "CommandeClientDetails",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_CommandesClients",
                table: "CommandesClients",
                column: "Id");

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
                name: "FK_Clients_utilisateurs_Id",
                table: "Clients",
                column: "Id",
                principalTable: "utilisateurs",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_CommandeClientDetails_Articles_ArticleId",
                table: "CommandeClientDetails",
                column: "ArticleId",
                principalTable: "Articles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_CommandeClientDetails_CommandesClients_CommandeClientId",
                table: "CommandeClientDetails",
                column: "CommandeClientId",
                principalTable: "CommandesClients",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_CommandeFournisseurDetails_Articles_ArticleId",
                table: "CommandeFournisseurDetails",
                column: "ArticleId",
                principalTable: "Articles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_CommandeFournisseurDetails_CommandesFournisseurs_CommandeFo~",
                table: "CommandeFournisseurDetails",
                column: "CommandeFournisseurId",
                principalTable: "CommandesFournisseurs",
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
                name: "FK_InventaireDetails_Inventaires_InventaireId",
                table: "InventaireDetails",
                column: "InventaireId",
                principalTable: "Inventaires",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_PanierDetails_Articles_ArticleId",
                table: "PanierDetails",
                column: "ArticleId",
                principalTable: "Articles",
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
    }
}
