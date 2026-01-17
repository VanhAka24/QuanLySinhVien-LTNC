using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class InitAll : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "MonHoc",
                columns: table => new
                {
                    MaMon = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    TenMon = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    SoTinChi = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MonHoc", x => x.MaMon);
                });

            migrationBuilder.CreateTable(
                name: "NganhHoc",
                columns: table => new
                {
                    MaNganh = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    TenNganh = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NganhHoc", x => x.MaNganh);
                });

            migrationBuilder.CreateTable(
                name: "Role",
                columns: table => new
                {
                    RoleId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Role", x => x.RoleId);
                });

            migrationBuilder.CreateTable(
                name: "UserAccount",
                columns: table => new
                {
                    UserAccountId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Username = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    PasswordSalt = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserAccount", x => x.UserAccountId);
                });

            migrationBuilder.CreateTable(
                name: "LopHoc",
                columns: table => new
                {
                    MaLop = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    TenLop = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    MaNganh = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LopHoc", x => x.MaLop);
                    table.ForeignKey(
                        name: "FK_LopHoc_NganhHoc_MaNganh",
                        column: x => x.MaNganh,
                        principalTable: "NganhHoc",
                        principalColumn: "MaNganh",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "UserRole",
                columns: table => new
                {
                    UserAccountId = table.Column<int>(type: "int", nullable: false),
                    RoleId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserRole", x => new { x.UserAccountId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_UserRole_Role_RoleId",
                        column: x => x.RoleId,
                        principalTable: "Role",
                        principalColumn: "RoleId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserRole_UserAccount_UserAccountId",
                        column: x => x.UserAccountId,
                        principalTable: "UserAccount",
                        principalColumn: "UserAccountId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SinhVien",
                columns: table => new
                {
                    MaSV = table.Column<int>(type: "int", nullable: false),
                    HoTen = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    NgaySinh = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GioiTinh = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    MaLop = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    SoDienThoai = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    DiaChi = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SinhVien", x => x.MaSV);
                    table.ForeignKey(
                        name: "FK_SinhVien_LopHoc_MaLop",
                        column: x => x.MaLop,
                        principalTable: "LopHoc",
                        principalColumn: "MaLop",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "KetQua",
                columns: table => new
                {
                    MaSV = table.Column<int>(type: "int", nullable: false),
                    MaMon = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    DiemSo = table.Column<double>(type: "float", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KetQua", x => new { x.MaSV, x.MaMon });
                    table.ForeignKey(
                        name: "FK_KetQua_MonHoc_MaMon",
                        column: x => x.MaMon,
                        principalTable: "MonHoc",
                        principalColumn: "MaMon",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_KetQua_SinhVien_MaSV",
                        column: x => x.MaSV,
                        principalTable: "SinhVien",
                        principalColumn: "MaSV",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "MonHoc",
                columns: new[] { "MaMon", "SoTinChi", "TenMon" },
                values: new object[,]
                {
                    { "AI", 3, "Tri tue nhan tao" },
                    { "CSDL", 3, "Co so du lieu" },
                    { "CTDL", 3, "Cau truc du lieu va giai thuat" },
                    { "NET", 3, "Lap trinh .NET" },
                    { "OOP", 3, "Lap trinh huong doi tuong" }
                });

            migrationBuilder.InsertData(
                table: "NganhHoc",
                columns: new[] { "MaNganh", "TenNganh" },
                values: new object[,]
                {
                    { "BCSE", "BCSE" },
                    { "ECE", "ECE" },
                    { "ESAS", "ESAS" },
                    { "FTH", "FTH" },
                    { "MJM", "MJM" }
                });

            migrationBuilder.InsertData(
                table: "Role",
                columns: new[] { "RoleId", "RoleName" },
                values: new object[,]
                {
                    { 1, "Admin" },
                    { 2, "Teacher" },
                    { 3, "Viewer" }
                });

            migrationBuilder.InsertData(
                table: "UserAccount",
                columns: new[] { "UserAccountId", "FullName", "IsActive", "PasswordHash", "PasswordSalt", "Username" },
                values: new object[,]
                {
                    { 1, "Administrator", true, "D5xqA+LV34c7zLzYOa1LYFyH91bIdi5nEYd372ruFNU=", "AAAAAAAAAAAAAAAAAAAAAA==", "admin" },
                    { 2, "Teacher", true, "e96TEagHZUbofi4FqRR66YMRu19RlcupdHIcFKfyG5M=", "AQEBAQEBAQEBAQEBAQEBAQ==", "teacher" },
                    { 3, "Viewer", true, "rLBY+AyHQ/MDhNoTr7qSgYQMiL4NfwGQaIkcPIM5a1U=", "AgICAgICAgICAgICAgICAg==", "viewer" }
                });

            migrationBuilder.InsertData(
                table: "LopHoc",
                columns: new[] { "MaLop", "MaNganh", "TenLop" },
                values: new object[,]
                {
                    { "BCSE2020", "BCSE", "BCSE2020" },
                    { "BCSE2021", "BCSE", "BCSE2021" },
                    { "BCSE2022", "BCSE", "BCSE2022" },
                    { "BCSE2023", "BCSE", "BCSE2023" },
                    { "BCSE2024", "BCSE", "BCSE2024" },
                    { "BCSE2025", "BCSE", "BCSE2025" },
                    { "ECE2020", "ECE", "ECE2020" },
                    { "ECE2021", "ECE", "ECE2021" },
                    { "ECE2022", "ECE", "ECE2022" },
                    { "ECE2023", "ECE", "ECE2023" },
                    { "ECE2024", "ECE", "ECE2024" },
                    { "ECE2025", "ECE", "ECE2025" },
                    { "ESAS2020", "ESAS", "ESAS2020" },
                    { "ESAS2021", "ESAS", "ESAS2021" },
                    { "ESAS2022", "ESAS", "ESAS2022" },
                    { "ESAS2023", "ESAS", "ESAS2023" },
                    { "ESAS2024", "ESAS", "ESAS2024" },
                    { "ESAS2025", "ESAS", "ESAS2025" },
                    { "FTH2020", "FTH", "FTH2020" },
                    { "FTH2021", "FTH", "FTH2021" },
                    { "FTH2022", "FTH", "FTH2022" },
                    { "FTH2023", "FTH", "FTH2023" },
                    { "FTH2024", "FTH", "FTH2024" },
                    { "FTH2025", "FTH", "FTH2025" },
                    { "MJM2020", "MJM", "MJM2020" },
                    { "MJM2021", "MJM", "MJM2021" },
                    { "MJM2022", "MJM", "MJM2022" },
                    { "MJM2023", "MJM", "MJM2023" },
                    { "MJM2024", "MJM", "MJM2024" },
                    { "MJM2025", "MJM", "MJM2025" }
                });

            migrationBuilder.InsertData(
                table: "UserRole",
                columns: new[] { "RoleId", "UserAccountId" },
                values: new object[,]
                {
                    { 1, 1 },
                    { 2, 2 },
                    { 3, 3 }
                });

            migrationBuilder.InsertData(
                table: "SinhVien",
                columns: new[] { "MaSV", "DiaChi", "Email", "GioiTinh", "HoTen", "MaLop", "NgaySinh", "SoDienThoai" },
                values: new object[,]
                {
                    { 23110001, "Ha Noi", "a23110001@fate.edu", "Nam", "Nguyen Van A", "BCSE2023", new DateTime(2004, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "0900000001" },
                    { 23110002, "Hai Phong", "b23110002@fate.edu", "Nữ", "Tran Thi B", "BCSE2023", new DateTime(2004, 6, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "0900000002" },
                    { 23110003, "Da Nang", "c23110003@fate.edu", "Nam", "Le Van C", "MJM2023", new DateTime(2004, 3, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "0900000003" }
                });

            migrationBuilder.InsertData(
                table: "KetQua",
                columns: new[] { "MaMon", "MaSV", "DiemSo" },
                values: new object[,]
                {
                    { "CSDL", 23110001, 8.5 },
                    { "OOP", 23110001, 7.7999999999999998 },
                    { "CSDL", 23110002, 9.0 },
                    { "NET", 23110003, 8.0 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_KetQua_MaMon",
                table: "KetQua",
                column: "MaMon");

            migrationBuilder.CreateIndex(
                name: "IX_LopHoc_MaNganh",
                table: "LopHoc",
                column: "MaNganh");

            migrationBuilder.CreateIndex(
                name: "IX_SinhVien_MaLop",
                table: "SinhVien",
                column: "MaLop");

            migrationBuilder.CreateIndex(
                name: "IX_UserRole_RoleId",
                table: "UserRole",
                column: "RoleId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "KetQua");

            migrationBuilder.DropTable(
                name: "UserRole");

            migrationBuilder.DropTable(
                name: "MonHoc");

            migrationBuilder.DropTable(
                name: "SinhVien");

            migrationBuilder.DropTable(
                name: "Role");

            migrationBuilder.DropTable(
                name: "UserAccount");

            migrationBuilder.DropTable(
                name: "LopHoc");

            migrationBuilder.DropTable(
                name: "NganhHoc");
        }
    }
}
