using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LanTian.Solution.Core.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitDatatable202603251019 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "leader_id",
                table: "lan_tian_department",
                type: "bigint",
                nullable: true,
                comment: "部门负责人id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "leader_id",
                table: "lan_tian_department");
        }
    }
}
