using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace LanTian.Solution.Core.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitDatabase20251022 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "lan_tian_department",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false, comment: "id主键")
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    department_name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false, comment: "部门名称"),
                    remark = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true, comment: "备注"),
                    department_leader = table.Column<string>(type: "jsonb", nullable: true, comment: "部门负责人"),
                    create_time = table.Column<DateTime>(type: "timestamp", nullable: false, comment: "创建时间"),
                    is_deleted = table.Column<int>(type: "integer", nullable: false, comment: "软删  1-未删除 2-已删除")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_lan_tian_department", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "lan_tian_device_upkeep",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false, comment: "id主键")
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    device_number = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false, comment: "设备编码"),
                    device_type = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false, comment: "设备类型"),
                    upkeep_cycle = table.Column<int>(type: "integer", nullable: false, comment: "保养周期（月）"),
                    upkeep_next_date = table.Column<DateTime>(type: "timestamp", nullable: true, comment: "下次保养时间"),
                    upkeep_last_date = table.Column<DateTime>(type: "timestamp", nullable: true, comment: "上次保养时间"),
                    create_time = table.Column<DateTime>(type: "timestamp", nullable: false, comment: "创建时间"),
                    is_deleted = table.Column<int>(type: "integer", nullable: false, comment: "软删  1-未删除 2-已删除")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_lan_tian_device_upkeep", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "lan_tian_device_upkeep_statement",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false, comment: "id主键")
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    device_number = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false, comment: "设备编码"),
                    device_type = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false, comment: "设备类型"),
                    upkeep_cycle = table.Column<int>(type: "integer", nullable: false, comment: "保养周期（月）"),
                    description = table.Column<string>(type: "text", nullable: true, comment: "保养描述"),
                    employee_id = table.Column<long>(type: "bigint", nullable: false, comment: "维护人id"),
                    employee_name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false, comment: "维护人姓名"),
                    this_upkeep_time = table.Column<DateTime>(type: "timestamp", nullable: true, comment: "本次应保养时间"),
                    is_timeout = table.Column<int>(type: "integer", nullable: false, comment: "是否超时保养：1-否 2-是"),
                    generate_costs = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false, comment: "产生的费用"),
                    reality_upkeep_time = table.Column<DateTime>(type: "timestamp", nullable: false, comment: "实际保养时间"),
                    create_time = table.Column<DateTime>(type: "timestamp", nullable: false, comment: "创建时间"),
                    is_deleted = table.Column<int>(type: "integer", nullable: false, comment: "软删  1-未删除 2-已删除")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_lan_tian_device_upkeep_statement", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "lan_tian_dictionary",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false, comment: "id主键")
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    key = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false, comment: "键"),
                    value = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false, comment: "值"),
                    description = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true, comment: "描述"),
                    type = table.Column<int>(type: "integer", nullable: false, comment: "类型  0-创建类型"),
                    create_time = table.Column<DateTime>(type: "timestamp", nullable: false, comment: "创建时间"),
                    is_deleted = table.Column<int>(type: "integer", nullable: false, comment: "软删  1-未删除 2-已删除")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_lan_tian_dictionary", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "lan_tian_menu",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false, comment: "id主键")
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    path = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true, comment: "路由"),
                    name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false, comment: "菜单名称"),
                    button_name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true, comment: "按钮名称"),
                    menu_name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false, comment: "菜单名称"),
                    parent_id = table.Column<long>(type: "bigint", nullable: true, comment: "父级id"),
                    description = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true, comment: "描述"),
                    component = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true, comment: "组件"),
                    icon = table.Column<string>(type: "text", nullable: true, comment: "图标"),
                    is_button = table.Column<int>(type: "integer", nullable: false, comment: "是否是按钮 1-否 2-是"),
                    menu_code = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true, comment: "菜单或按钮编码"),
                    level = table.Column<int>(type: "integer", nullable: false, comment: "层级"),
                    create_time = table.Column<DateTime>(type: "timestamp", nullable: false, comment: "创建时间"),
                    is_deleted = table.Column<int>(type: "integer", nullable: false, comment: "软删  1-未删除 2-已删除")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_lan_tian_menu", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "lan_tian_mobile_permissions",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false, comment: "id主键")
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    permission_name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false, comment: "权限项名称"),
                    parent_id = table.Column<long>(type: "bigint", nullable: true, comment: "父级id"),
                    remark = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true, comment: "备注"),
                    permission_code = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true, comment: "权限项编码"),
                    create_time = table.Column<DateTime>(type: "timestamp", nullable: false, comment: "创建时间"),
                    is_deleted = table.Column<int>(type: "integer", nullable: false, comment: "软删  1-未删除 2-已删除")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_lan_tian_mobile_permissions", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "lan_tian_operation_log",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false, comment: "id主键")
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    employee_id = table.Column<long>(type: "bigint", nullable: false, comment: "员工id"),
                    employee_name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false, comment: "员工姓名"),
                    operation_name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false, comment: "操作项目的名称"),
                    api_path = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false, comment: "接口地址"),
                    request_message = table.Column<string>(type: "text", nullable: true, comment: "请求参数"),
                    response_message = table.Column<string>(type: "text", nullable: true, comment: "响应参数"),
                    create_time = table.Column<DateTime>(type: "timestamp", nullable: false, comment: "创建时间"),
                    is_deleted = table.Column<int>(type: "integer", nullable: false, comment: "软删  1-未删除 2-已删除")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_lan_tian_operation_log", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "lan_tian_role",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false, comment: "id主键")
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    role_name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false, comment: "角色（职位）名称"),
                    remark = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true, comment: "备注"),
                    permissions = table.Column<long[]>(type: "bigint[]", nullable: true, comment: "权限项"),
                    mobile_permissions = table.Column<long[]>(type: "bigint[]", nullable: true, comment: "移动端权限项"),
                    create_time = table.Column<DateTime>(type: "timestamp", nullable: false, comment: "创建时间"),
                    is_deleted = table.Column<int>(type: "integer", nullable: false, comment: "软删  1-未删除 2-已删除")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_lan_tian_role", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "lan_tian_shift_info",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false, comment: "id主键")
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    shift_name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false, comment: "班次名称"),
                    begin_time = table.Column<TimeSpan>(type: "time", nullable: false, comment: "开始时间"),
                    end_time = table.Column<TimeSpan>(type: "time", nullable: false, comment: "结束时间"),
                    remark = table.Column<string>(type: "text", nullable: true, comment: "备注"),
                    create_time = table.Column<DateTime>(type: "timestamp", nullable: false, comment: "创建时间"),
                    is_deleted = table.Column<int>(type: "integer", nullable: false, comment: "软删  1-未删除 2-已删除")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_lan_tian_shift_info", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "lan_tian_user_info",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false, comment: "id主键")
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false, comment: "用户名称"),
                    cellphone = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false, comment: "联系方式"),
                    address = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false, comment: "地址"),
                    create_time = table.Column<DateTime>(type: "timestamp", nullable: false, comment: "创建时间"),
                    is_deleted = table.Column<int>(type: "integer", nullable: false, comment: "软删  1-未删除 2-已删除")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_lan_tian_user_info", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "lan_tian_version_app",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false, comment: "id主键")
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    version = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true, comment: "app版本号"),
                    edit_date = table.Column<DateTime>(type: "timestamp", nullable: true, comment: "更新时间"),
                    is_update = table.Column<int>(type: "integer", nullable: true, comment: "是否需要强制更新 0：不需要 1：需要"),
                    data_version = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true, comment: "数据库版本"),
                    source = table.Column<int>(type: "integer", nullable: true, comment: "类型 1:app"),
                    create_time = table.Column<DateTime>(type: "timestamp", nullable: false, comment: "创建时间"),
                    is_deleted = table.Column<int>(type: "integer", nullable: false, comment: "软删  1-未删除 2-已删除")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_lan_tian_version_app", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "lan_tian_employee",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false, comment: "id主键")
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    real_name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false, comment: "真实姓名"),
                    user_name = table.Column<string>(type: "text", nullable: false, comment: "用户名"),
                    cellphone = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false, comment: "手机号"),
                    job_name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true, comment: "岗位名称"),
                    shift_id = table.Column<long>(type: "bigint", nullable: true, comment: "班次id"),
                    sex = table.Column<int>(type: "integer", nullable: false, comment: " 性别 1-男 2-女"),
                    remark = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true, comment: "备注"),
                    login_permissions = table.Column<int>(type: "integer", nullable: false, comment: "登录权限 1-无权限 2-web权限  3-app权限 4-小程序权限  5-所有权限"),
                    department_id = table.Column<long>(type: "bigint", nullable: true, comment: "部门id"),
                    status = table.Column<int>(type: "integer", nullable: false, comment: "员工状态 1-正常 2-离职"),
                    age = table.Column<int>(type: "integer", nullable: true, comment: "年龄"),
                    photoPath = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true, comment: "照片地址"),
                    passwordHash = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true, comment: "密码"),
                    passwordSalt = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true, comment: "盐"),
                    create_time = table.Column<DateTime>(type: "timestamp", nullable: false, comment: "创建时间"),
                    is_deleted = table.Column<int>(type: "integer", nullable: false, comment: "软删  1-未删除 2-已删除")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_lan_tian_employee", x => x.id);
                    table.ForeignKey(
                        name: "FK_lan_tian_employee_lan_tian_department_department_id",
                        column: x => x.department_id,
                        principalTable: "lan_tian_department",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_lan_tian_employee_lan_tian_shift_info_shift_id",
                        column: x => x.shift_id,
                        principalTable: "lan_tian_shift_info",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "lan_tian_employee_role_relation",
                columns: table => new
                {
                    employee_id = table.Column<long>(type: "bigint", nullable: false),
                    role_id = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_lan_tian_employee_role_relation", x => new { x.employee_id, x.role_id });
                    table.ForeignKey(
                        name: "FK_lan_tian_employee_role_relation_lan_tian_employee_employee_~",
                        column: x => x.employee_id,
                        principalTable: "lan_tian_employee",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_lan_tian_employee_role_relation_lan_tian_role_role_id",
                        column: x => x.role_id,
                        principalTable: "lan_tian_role",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_lan_tian_employee_department_id",
                table: "lan_tian_employee",
                column: "department_id");

            migrationBuilder.CreateIndex(
                name: "IX_lan_tian_employee_shift_id",
                table: "lan_tian_employee",
                column: "shift_id");

            migrationBuilder.CreateIndex(
                name: "IX_lan_tian_employee_role_relation_role_id",
                table: "lan_tian_employee_role_relation",
                column: "role_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "lan_tian_device_upkeep");

            migrationBuilder.DropTable(
                name: "lan_tian_device_upkeep_statement");

            migrationBuilder.DropTable(
                name: "lan_tian_dictionary");

            migrationBuilder.DropTable(
                name: "lan_tian_employee_role_relation");

            migrationBuilder.DropTable(
                name: "lan_tian_menu");

            migrationBuilder.DropTable(
                name: "lan_tian_mobile_permissions");

            migrationBuilder.DropTable(
                name: "lan_tian_operation_log");

            migrationBuilder.DropTable(
                name: "lan_tian_user_info");

            migrationBuilder.DropTable(
                name: "lan_tian_version_app");

            migrationBuilder.DropTable(
                name: "lan_tian_employee");

            migrationBuilder.DropTable(
                name: "lan_tian_role");

            migrationBuilder.DropTable(
                name: "lan_tian_department");

            migrationBuilder.DropTable(
                name: "lan_tian_shift_info");
        }
    }
}
