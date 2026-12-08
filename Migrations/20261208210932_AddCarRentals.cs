using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace GBC_Travel_Group_48.Migrations
{
    /// <inheritdoc />
    public partial class AddCarRentals : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CarRentals",
                columns: table => new
                {
                    CarRentalId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:IdentitySequenceOptions", "'100', '1', '', '', 'False', '1'")
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Company = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Model = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    CarType = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    PickupLocation = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    PricePerDay = table.Column<decimal>(type: "numeric", nullable: false),
                    CarsAvailable = table.Column<int>(type: "integer", nullable: false),
                    ImageUrl = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CarRentals", x => x.CarRentalId);
                });

            migrationBuilder.InsertData(
                table: "CarRentals",
                columns: new[] { "CarRentalId", "CarType", "CarsAvailable", "Company", "ImageUrl", "Model", "PickupLocation", "PricePerDay" },
                values: new object[,]
                {
                    { 1, "Sedan", 6, "Enterprise", null, "Toyota Corolla", "Toronto, ON", 59m },
                    { 2, "SUV", 4, "Avis", null, "Honda CR-V", "Toronto, ON", 85m },
                    { 3, "Convertible", 2, "Hertz", null, "Ford Mustang", "Vancouver, BC", 120m },
                    { 4, "Economy", 8, "Budget", null, "Kia Rio", "Ottawa, ON", 45m },
                    { 5, "Minivan", 3, "Enterprise", null, "Dodge Grand Caravan", "Calgary, AB", 95m }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CarRentals");
        }
    }
}
