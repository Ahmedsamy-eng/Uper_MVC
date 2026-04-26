using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Web_Ahmed_Atef_524072_W2.Migrations
{
    /// <inheritdoc />
    public partial class init78 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_drivers_Users_UserId",
                table: "drivers");

            migrationBuilder.DropForeignKey(
                name: "FK_VehicleTypes_Users_UserId",
                table: "VehicleTypes");

            migrationBuilder.AddForeignKey(
                name: "FK_drivers_Users_UserId",
                table: "drivers",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "UserId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_VehicleTypes_Users_UserId",
                table: "VehicleTypes",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "UserId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_drivers_Users_UserId",
                table: "drivers");

            migrationBuilder.DropForeignKey(
                name: "FK_VehicleTypes_Users_UserId",
                table: "VehicleTypes");

            migrationBuilder.AddForeignKey(
                name: "FK_drivers_Users_UserId",
                table: "drivers",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_VehicleTypes_Users_UserId",
                table: "VehicleTypes",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "UserId");
        }
    }
}
