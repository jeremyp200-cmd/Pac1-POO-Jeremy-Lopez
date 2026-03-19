using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PersonsApp.Migrations
{
    /// <inheritdoc />
    public partial class AddRelationPersonsWhiteCountries : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CountryEntityId",
                table: "persons",
                type: "TEXT",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_persons_CountryEntityId",
                table: "persons",
                column: "CountryEntityId");

            migrationBuilder.AddForeignKey(
                name: "FK_persons_countries_CountryEntityId",
                table: "persons",
                column: "CountryEntityId",
                principalTable: "countries",
                principalColumn: "id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_persons_countries_CountryEntityId",
                table: "persons");

            migrationBuilder.DropIndex(
                name: "IX_persons_CountryEntityId",
                table: "persons");

            migrationBuilder.DropColumn(
                name: "CountryEntityId",
                table: "persons");
        }
    }
}
