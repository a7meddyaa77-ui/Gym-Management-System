using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Gym_ManagementSystem__1.Migrations
{
    /// <inheritdoc />
    public partial class RenameAddressStateTOStreet : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Address_State",
                table: "Trainers",
                newName: "Address_Street");

            migrationBuilder.RenameColumn(
                name: "Address_State",
                table: "Members",
                newName: "Address_Street");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Address_Street",
                table: "Trainers",
                newName: "Address_State");

            migrationBuilder.RenameColumn(
                name: "Address_Street",
                table: "Members",
                newName: "Address_State");
        }
    }
}
