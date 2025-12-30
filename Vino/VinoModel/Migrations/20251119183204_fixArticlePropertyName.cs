using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VinoModel.Migrations
{
    /// <inheritdoc />
    public partial class fixArticlePropertyName : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ReapronAuto",
                table: "articles",
                newName: "ReaproAuto");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ReaproAuto",
                table: "articles",
                newName: "ReapronAuto");
        }
    }
}
