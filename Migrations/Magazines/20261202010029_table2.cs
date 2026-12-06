using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace HanesKMVCApp.Migrations.Magazines
{
    /// <inheritdoc />
    public partial class table2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "MagazineIssues",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MagazineIssues", x => x.ID);
                });

            migrationBuilder.InsertData(
                table: "MagazineIssues",
                columns: new[] { "ID", "Title" },
                values: new object[,]
                {
                    { 19, "Pretty Princesses" },
                    { 22, "Going Bananas" },
                    { 26, "Lace and Luxury" },
                    { 31, "Fright Night" },
                    { 45, "Turkey Time" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MagazineIssues");
        }
    }
}
