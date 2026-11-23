using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Gym_ManagementSystem__1.Migrations
{
    /// <inheritdoc />
    public partial class FixSeesionDateConstratin : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "SessionEndDateAfterStartDateConstraint ",
                table: "Sessions");

            migrationBuilder.AddCheckConstraint(
                name: "SessionEndDateAfterStartDateConstraint",
                table: "Sessions",
                sql: "[EndDate]>[StartDate]");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "SessionEndDateAfterStartDateConstraint",
                table: "Sessions");

            migrationBuilder.AddCheckConstraint(
                name: "SessionEndDateAfterStartDateConstraint ",
                table: "Sessions",
                sql: "[EndDate]>[StartDate]");
        }
    }
}
