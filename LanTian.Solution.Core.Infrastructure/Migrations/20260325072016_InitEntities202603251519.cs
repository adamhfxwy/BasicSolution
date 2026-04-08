using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace LanTian.Solution.Core.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitEntities202603251519 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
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

            migrationBuilder.CreateTable(
                name: "lantian_follow_up_level_info",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false, comment: "主键")
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    level = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false, comment: "级别"),
                    create_time = table.Column<DateTime>(type: "timestamp", nullable: false, comment: "创建时间"),
                    is_deleted = table.Column<int>(type: "integer", nullable: false, comment: "软删  1-未删除 2-已删除")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_lantian_follow_up_level_info", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "lantian_project_category_info",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false, comment: "主键")
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    category_name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false, comment: "类别名称"),
                    create_time = table.Column<DateTime>(type: "timestamp", nullable: false, comment: "创建时间"),
                    is_deleted = table.Column<int>(type: "integer", nullable: false, comment: "软删  1-未删除 2-已删除")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_lantian_project_category_info", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "lantian_customer_data_info",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false, comment: "主键")
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    level_id = table.Column<long>(type: "bigint", nullable: true, comment: "级别id"),
                    customer_name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false, comment: "客户名称"),
                    region = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true, comment: "行政区域"),
                    unit_nature = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true, comment: "单位性质"),
                    project_category_id = table.Column<long>(type: "bigint", nullable: true, comment: "项目类别id"),
                    project_number = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true, comment: "项目编号"),
                    project_name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true, comment: "项目名称"),
                    employee_id = table.Column<long>(type: "bigint", nullable: true, comment: "负责人id"),
                    project_year = table.Column<int>(type: "integer", nullable: true, comment: "项目年度"),
                    content = table.Column<string>(type: "text", nullable: true, comment: "招标内容"),
                    budget = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: true, comment: "招标预算"),
                    winning_bidder = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true, comment: "中标单位"),
                    winning_amount = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: true, comment: "中标金额（万元）"),
                    signing_date = table.Column<DateTime>(type: "timestamp", nullable: true, comment: "合同签订时间"),
                    expiration_date = table.Column<DateTime>(type: "timestamp", nullable: true, comment: "合同到期时间"),
                    service_period = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true, comment: "服务期限"),
                    payment_collection = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: true, comment: "已回款"),
                    payment_progress = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: true, comment: "回款进度"),
                    agent_unit = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true, comment: "代理单位"),
                    agent_unit_contact = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true, comment: "代理机构联系方式"),
                    agency_fee = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: true, comment: "代理费"),
                    is_pay = table.Column<int>(type: "integer", nullable: true, comment: "是否缴纳 1-否  2-是"),
                    website_link = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true, comment: "网站链接"),
                    create_time = table.Column<DateTime>(type: "timestamp", nullable: false, comment: "创建时间"),
                    is_deleted = table.Column<int>(type: "integer", nullable: false, comment: "软删  1-未删除 2-已删除")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_lantian_customer_data_info", x => x.id);
                    table.ForeignKey(
                        name: "FK_lantian_customer_data_info_lan_tian_employee_employee_id",
                        column: x => x.employee_id,
                        principalTable: "lan_tian_employee",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_lantian_customer_data_info_lantian_follow_up_level_info_lev~",
                        column: x => x.level_id,
                        principalTable: "lantian_follow_up_level_info",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_lantian_customer_data_info_lantian_project_category_info_pr~",
                        column: x => x.project_category_id,
                        principalTable: "lantian_project_category_info",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "lantian_payment_record",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false, comment: "主键")
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    payment_date = table.Column<DateTime>(type: "timestamp", nullable: false, comment: "回款日期"),
                    amount = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false, comment: "金额"),
                    customer_data_id = table.Column<long>(type: "bigint", nullable: false, comment: "客户数据id"),
                    remark = table.Column<string>(type: "text", nullable: true, comment: "备注"),
                    create_time = table.Column<DateTime>(type: "timestamp", nullable: false, comment: "创建时间"),
                    is_deleted = table.Column<int>(type: "integer", nullable: false, comment: "软删  1-未删除 2-已删除")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_lantian_payment_record", x => x.id);
                    table.ForeignKey(
                        name: "FK_lantian_payment_record_lantian_customer_data_info_customer_~",
                        column: x => x.customer_data_id,
                        principalTable: "lantian_customer_data_info",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_lantian_customer_data_info_employee_id",
                table: "lantian_customer_data_info",
                column: "employee_id");

            migrationBuilder.CreateIndex(
                name: "IX_lantian_customer_data_info_level_id",
                table: "lantian_customer_data_info",
                column: "level_id");

            migrationBuilder.CreateIndex(
                name: "IX_lantian_customer_data_info_project_category_id",
                table: "lantian_customer_data_info",
                column: "project_category_id");

            migrationBuilder.CreateIndex(
                name: "IX_lantian_payment_record_customer_data_id",
                table: "lantian_payment_record",
                column: "customer_data_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "lantian_payment_record");

            migrationBuilder.DropTable(
                name: "lantian_customer_data_info");

            migrationBuilder.DropTable(
                name: "lantian_follow_up_level_info");

            migrationBuilder.DropTable(
                name: "lantian_project_category_info");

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
    }
}
