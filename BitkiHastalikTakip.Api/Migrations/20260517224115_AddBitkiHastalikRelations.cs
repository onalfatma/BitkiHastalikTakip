using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace BitkiHastalikTakip.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddBitkiHastalikRelations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DiseaseName",
                table: "DiseaseCases");

            migrationBuilder.DropColumn(
                name: "PlantName",
                table: "DiseaseCases");

            migrationBuilder.AddColumn<int>(
                name: "BitkiId",
                table: "DiseaseCases",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "HastalikId",
                table: "DiseaseCases",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "Bitkiler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ad = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Bitkiler", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Hastaliklar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ad = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    BitkiId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Hastaliklar", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Hastaliklar_Bitkiler_BitkiId",
                        column: x => x.BitkiId,
                        principalTable: "Bitkiler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Bitkiler",
                columns: new[] { "Id", "Ad" },
                values: new object[,]
                {
                    { 1, "Buğday" },
                    { 2, "Domates" },
                    { 3, "Mısır" },
                    { 4, "Biber" }
                });

            migrationBuilder.InsertData(
                table: "Hastaliklar",
                columns: new[] { "Id", "Ad", "BitkiId" },
                values: new object[,]
                {
                    { 1, "Sarı Pas", 1 },
                    { 2, "Septoria", 1 },
                    { 3, "Külleme", 1 },
                    { 4, "Erken Yanıklık", 2 },
                    { 5, "Geç Yanıklık", 2 },
                    { 6, "Bakteriyel Leke", 2 },
                    { 7, "Yaprak Lekesi", 3 },
                    { 8, "Kök Çürüklüğü", 3 },
                    { 9, "Antraknoz", 4 },
                    { 10, "Bakteriyel Solgunluk", 4 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_DiseaseCases_BitkiId",
                table: "DiseaseCases",
                column: "BitkiId");

            migrationBuilder.CreateIndex(
                name: "IX_DiseaseCases_HastalikId",
                table: "DiseaseCases",
                column: "HastalikId");

            migrationBuilder.CreateIndex(
                name: "IX_Hastaliklar_BitkiId",
                table: "Hastaliklar",
                column: "BitkiId");

            migrationBuilder.AddForeignKey(
                name: "FK_DiseaseCases_Bitkiler_BitkiId",
                table: "DiseaseCases",
                column: "BitkiId",
                principalTable: "Bitkiler",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_DiseaseCases_Hastaliklar_HastalikId",
                table: "DiseaseCases",
                column: "HastalikId",
                principalTable: "Hastaliklar",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DiseaseCases_Bitkiler_BitkiId",
                table: "DiseaseCases");

            migrationBuilder.DropForeignKey(
                name: "FK_DiseaseCases_Hastaliklar_HastalikId",
                table: "DiseaseCases");

            migrationBuilder.DropTable(
                name: "Hastaliklar");

            migrationBuilder.DropTable(
                name: "Bitkiler");

            migrationBuilder.DropIndex(
                name: "IX_DiseaseCases_BitkiId",
                table: "DiseaseCases");

            migrationBuilder.DropIndex(
                name: "IX_DiseaseCases_HastalikId",
                table: "DiseaseCases");

            migrationBuilder.DropColumn(
                name: "BitkiId",
                table: "DiseaseCases");

            migrationBuilder.DropColumn(
                name: "HastalikId",
                table: "DiseaseCases");

            migrationBuilder.AddColumn<string>(
                name: "DiseaseName",
                table: "DiseaseCases",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "PlantName",
                table: "DiseaseCases",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");
        }
    }
}
