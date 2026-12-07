using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SmartWorkSpaseADL.Migrations
{
    /// <inheritdoc />
    public partial class AddPayrollRelationships : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Payrolls_AspNetUsers_ApplicationuserId",
                table: "Payrolls");

            migrationBuilder.DropIndex(
                name: "IX_Payrolls_ApplicationuserId",
                table: "Payrolls");

            migrationBuilder.DropColumn(
                name: "IsClaimed",
                table: "Rewards");

            migrationBuilder.DropColumn(
                name: "PayPalNumber",
                table: "Rewards");

            migrationBuilder.DropColumn(
                name: "UsedAmount",
                table: "Rewards");

            migrationBuilder.DropColumn(
                name: "IsPaid",
                table: "Payrolls");

            migrationBuilder.AddColumn<int>(
                name: "PayrollId",
                table: "Rewards",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ApprovedAt",
                table: "Payrolls",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ApprovedById",
                table: "Payrolls",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "AttendanceDeductions",
                table: "Payrolls",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "Payrolls",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<decimal>(
                name: "GrossSalary",
                table: "Payrolls",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<DateTime>(
                name: "PaidAt",
                table: "Payrolls",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Status",
                table: "Payrolls",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "TotalDeductions",
                table: "Payrolls",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<int>(
                name: "PayrollId",
                table: "OvertimeSessions",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PayrollId",
                table: "Fines",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Rewards_PayrollId",
                table: "Rewards",
                column: "PayrollId");

            migrationBuilder.CreateIndex(
                name: "IX_Payrolls_ApplicationuserId_Year_Month",
                table: "Payrolls",
                columns: new[] { "ApplicationuserId", "Year", "Month" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Payrolls_ApprovedById",
                table: "Payrolls",
                column: "ApprovedById");

            migrationBuilder.CreateIndex(
                name: "IX_OvertimeSessions_PayrollId",
                table: "OvertimeSessions",
                column: "PayrollId");

            migrationBuilder.CreateIndex(
                name: "IX_Fines_PayrollId",
                table: "Fines",
                column: "PayrollId");

            migrationBuilder.AddForeignKey(
                name: "FK_Fines_Payrolls_PayrollId",
                table: "Fines",
                column: "PayrollId",
                principalTable: "Payrolls",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_OvertimeSessions_Payrolls_PayrollId",
                table: "OvertimeSessions",
                column: "PayrollId",
                principalTable: "Payrolls",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Payrolls_AspNetUsers_ApplicationuserId",
                table: "Payrolls",
                column: "ApplicationuserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Payrolls_AspNetUsers_ApprovedById",
                table: "Payrolls",
                column: "ApprovedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Rewards_Payrolls_PayrollId",
                table: "Rewards",
                column: "PayrollId",
                principalTable: "Payrolls",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Fines_Payrolls_PayrollId",
                table: "Fines");

            migrationBuilder.DropForeignKey(
                name: "FK_OvertimeSessions_Payrolls_PayrollId",
                table: "OvertimeSessions");

            migrationBuilder.DropForeignKey(
                name: "FK_Payrolls_AspNetUsers_ApplicationuserId",
                table: "Payrolls");

            migrationBuilder.DropForeignKey(
                name: "FK_Payrolls_AspNetUsers_ApprovedById",
                table: "Payrolls");

            migrationBuilder.DropForeignKey(
                name: "FK_Rewards_Payrolls_PayrollId",
                table: "Rewards");

            migrationBuilder.DropIndex(
                name: "IX_Rewards_PayrollId",
                table: "Rewards");

            migrationBuilder.DropIndex(
                name: "IX_Payrolls_ApplicationuserId_Year_Month",
                table: "Payrolls");

            migrationBuilder.DropIndex(
                name: "IX_Payrolls_ApprovedById",
                table: "Payrolls");

            migrationBuilder.DropIndex(
                name: "IX_OvertimeSessions_PayrollId",
                table: "OvertimeSessions");

            migrationBuilder.DropIndex(
                name: "IX_Fines_PayrollId",
                table: "Fines");

            migrationBuilder.DropColumn(
                name: "PayrollId",
                table: "Rewards");

            migrationBuilder.DropColumn(
                name: "ApprovedAt",
                table: "Payrolls");

            migrationBuilder.DropColumn(
                name: "ApprovedById",
                table: "Payrolls");

            migrationBuilder.DropColumn(
                name: "AttendanceDeductions",
                table: "Payrolls");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "Payrolls");

            migrationBuilder.DropColumn(
                name: "GrossSalary",
                table: "Payrolls");

            migrationBuilder.DropColumn(
                name: "PaidAt",
                table: "Payrolls");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "Payrolls");

            migrationBuilder.DropColumn(
                name: "TotalDeductions",
                table: "Payrolls");

            migrationBuilder.DropColumn(
                name: "PayrollId",
                table: "OvertimeSessions");

            migrationBuilder.DropColumn(
                name: "PayrollId",
                table: "Fines");

            migrationBuilder.AddColumn<bool>(
                name: "IsClaimed",
                table: "Rewards",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "PayPalNumber",
                table: "Rewards",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "UsedAmount",
                table: "Rewards",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<bool>(
                name: "IsPaid",
                table: "Payrolls",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateIndex(
                name: "IX_Payrolls_ApplicationuserId",
                table: "Payrolls",
                column: "ApplicationuserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Payrolls_AspNetUsers_ApplicationuserId",
                table: "Payrolls",
                column: "ApplicationuserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
