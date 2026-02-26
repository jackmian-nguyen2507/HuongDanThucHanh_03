using Microsoft.EntityFrameworkCore.Migrations;

namespace QuanLyBanHang.Migrations
{
    public partial class TaoCSDl : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "TenLoai",
                table: "HangSanXuat",
                newName: "TenHangSanXuat");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "TenHangSanXuat",
                table: "HangSanXuat",
                newName: "TenLoai");
        }
    }
}
