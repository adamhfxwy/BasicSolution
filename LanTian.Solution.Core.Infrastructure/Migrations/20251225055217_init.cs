using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LanTian.Solution.Core.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "OperId",
                table: "lan_tian_version_app",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<long>(
                name: "OperId",
                table: "lan_tian_user_info",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<long>(
                name: "OperId",
                table: "lan_tian_shift_info",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<long>(
                name: "OperId",
                table: "lan_tian_role",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<long>(
                name: "OperId",
                table: "lan_tian_operation_log",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<long>(
                name: "OperId",
                table: "lan_tian_mobile_permissions",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<long>(
                name: "OperId",
                table: "lan_tian_menu",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<long>(
                name: "OperId",
                table: "lan_tian_employee",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<long>(
                name: "OperId",
                table: "lan_tian_dictionary",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<long>(
                name: "OperId",
                table: "lan_tian_device_upkeep_statement",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<long>(
                name: "OperId",
                table: "lan_tian_device_upkeep",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<long>(
                name: "OperId",
                table: "lan_tian_department",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "OperId",
                table: "lan_tian_version_app");

            migrationBuilder.DropColumn(
                name: "OperId",
                table: "lan_tian_user_info");

            migrationBuilder.DropColumn(
                name: "OperId",
                table: "lan_tian_shift_info");

            migrationBuilder.DropColumn(
                name: "OperId",
                table: "lan_tian_role");

            migrationBuilder.DropColumn(
                name: "OperId",
                table: "lan_tian_operation_log");

            migrationBuilder.DropColumn(
                name: "OperId",
                table: "lan_tian_mobile_permissions");

            migrationBuilder.DropColumn(
                name: "OperId",
                table: "lan_tian_menu");

            migrationBuilder.DropColumn(
                name: "OperId",
                table: "lan_tian_employee");

            migrationBuilder.DropColumn(
                name: "OperId",
                table: "lan_tian_dictionary");

            migrationBuilder.DropColumn(
                name: "OperId",
                table: "lan_tian_device_upkeep_statement");

            migrationBuilder.DropColumn(
                name: "OperId",
                table: "lan_tian_device_upkeep");

            migrationBuilder.DropColumn(
                name: "OperId",
                table: "lan_tian_department");
        }
    }
}
