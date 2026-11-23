using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Gym_ManagementSystem__1.Migrations
{
    /// <inheritdoc />
    public partial class FixSeesion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "SessionEndDateAfterStartDateConstraint ",
                table: "Sessions");

            migrationBuilder.DropCheckConstraint(
                name: "PlanDurationChect",
                table: "Plans");

            migrationBuilder.AddCheckConstraint(
                name: "SessionEndDateAfterStartDateConstraint ",
                table: "Sessions",
                sql: "[EndDate]>[StartDate]");

            migrationBuilder.AddCheckConstraint(
                name: "PlanDurationChect",
                table: "Plans",
                sql: "DurationInDays Between 1 and 365");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "SessionEndDateAfterStartDateConstraint ",
                table: "Sessions");

            migrationBuilder.DropCheckConstraint(
                name: "PlanDurationChect",
                table: "Plans");

            migrationBuilder.AddCheckConstraint(
                name: "SessionEndDateAfterStartDateConstraint ",
                table: "Sessions",
                sql: "End date must be after start date");

            migrationBuilder.AddCheckConstraint(
                name: "PlanDurationChect",
                table: "Plans",
                sql: "DurationDays Between 1 and 365");
        }
    }
}
