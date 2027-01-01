using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProjetoHotelAviao.Migrations
{
    /// <inheritdoc />
    public partial class AddFlightDateCapacities : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "FlightDateCapacities",
                columns: table => new
                {
                    FlightId = table.Column<int>(type: "int", nullable: false),
                    TravelDate = table.Column<DateTime>(type: "date", nullable: false),
                    ReservedPassengers = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    ReservedPets = table.Column<int>(type: "int", nullable: false, defaultValue: 0)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FlightDateCapacities", x => new { x.FlightId, x.TravelDate });
                    table.ForeignKey(
                        name: "FK_FlightDateCapacities_Flights_FlightId",
                        column: x => x.FlightId,
                        principalTable: "Flights",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "FlightDateCapacities");
        }
    }
}
