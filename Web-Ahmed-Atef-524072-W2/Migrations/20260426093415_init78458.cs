using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Web_Ahmed_Atef_524072_W2.Migrations
{
    /// <inheritdoc />
    public partial class init78458 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_rides_drivers_DriverId",
                table: "rides");

            migrationBuilder.AlterColumn<int>(
                name: "DriverId",
                table: "rides",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_rides_drivers_DriverId",
                table: "rides",
                column: "DriverId",
                principalTable: "drivers",
                principalColumn: "DriverId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_rides_drivers_DriverId",
                table: "rides");

            migrationBuilder.AlterColumn<int>(
                name: "DriverId",
                table: "rides",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_rides_drivers_DriverId",
                table: "rides",
                column: "DriverId",
                principalTable: "drivers",
                principalColumn: "DriverId");
        }
    }
}
