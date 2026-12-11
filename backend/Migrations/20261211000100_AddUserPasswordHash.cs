using backend.Data;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
#nullable disable
namespace backend.Migrations;
[DbContext(typeof(AppDbContext))]
[Migration("20261211000100_AddUserPasswordHash")]
public partial class AddUserPasswordHash : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder) => migrationBuilder.AddColumn<string>(
        name: "password_hash", table: "users", type: "character varying(500)", maxLength: 500, nullable: false, defaultValue: "");
    protected override void Down(MigrationBuilder migrationBuilder) => migrationBuilder.DropColumn(name: "password_hash", table: "users");
}