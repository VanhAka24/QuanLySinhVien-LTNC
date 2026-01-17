using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class UpdateSchemaNew : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "KetQua",
                keyColumns: new[] { "MaMon", "MaSV" },
                keyValues: new object[] { "CSDL", 23110001 });

            migrationBuilder.DeleteData(
                table: "KetQua",
                keyColumns: new[] { "MaMon", "MaSV" },
                keyValues: new object[] { "OOP", 23110001 });

            migrationBuilder.DeleteData(
                table: "KetQua",
                keyColumns: new[] { "MaMon", "MaSV" },
                keyValues: new object[] { "CSDL", 23110002 });

            migrationBuilder.DeleteData(
                table: "KetQua",
                keyColumns: new[] { "MaMon", "MaSV" },
                keyValues: new object[] { "NET", 23110003 });

            migrationBuilder.DeleteData(
                table: "LopHoc",
                keyColumn: "MaLop",
                keyValue: "BCSE2020");

            migrationBuilder.DeleteData(
                table: "LopHoc",
                keyColumn: "MaLop",
                keyValue: "BCSE2021");

            migrationBuilder.DeleteData(
                table: "LopHoc",
                keyColumn: "MaLop",
                keyValue: "BCSE2022");

            migrationBuilder.DeleteData(
                table: "LopHoc",
                keyColumn: "MaLop",
                keyValue: "BCSE2025");

            migrationBuilder.DeleteData(
                table: "LopHoc",
                keyColumn: "MaLop",
                keyValue: "ECE2020");

            migrationBuilder.DeleteData(
                table: "LopHoc",
                keyColumn: "MaLop",
                keyValue: "ECE2021");

            migrationBuilder.DeleteData(
                table: "LopHoc",
                keyColumn: "MaLop",
                keyValue: "ECE2022");

            migrationBuilder.DeleteData(
                table: "LopHoc",
                keyColumn: "MaLop",
                keyValue: "ECE2023");

            migrationBuilder.DeleteData(
                table: "LopHoc",
                keyColumn: "MaLop",
                keyValue: "ECE2024");

            migrationBuilder.DeleteData(
                table: "LopHoc",
                keyColumn: "MaLop",
                keyValue: "ECE2025");

            migrationBuilder.DeleteData(
                table: "LopHoc",
                keyColumn: "MaLop",
                keyValue: "ESAS2020");

            migrationBuilder.DeleteData(
                table: "LopHoc",
                keyColumn: "MaLop",
                keyValue: "ESAS2021");

            migrationBuilder.DeleteData(
                table: "LopHoc",
                keyColumn: "MaLop",
                keyValue: "ESAS2022");

            migrationBuilder.DeleteData(
                table: "LopHoc",
                keyColumn: "MaLop",
                keyValue: "ESAS2023");

            migrationBuilder.DeleteData(
                table: "LopHoc",
                keyColumn: "MaLop",
                keyValue: "ESAS2024");

            migrationBuilder.DeleteData(
                table: "LopHoc",
                keyColumn: "MaLop",
                keyValue: "ESAS2025");

            migrationBuilder.DeleteData(
                table: "LopHoc",
                keyColumn: "MaLop",
                keyValue: "FTH2020");

            migrationBuilder.DeleteData(
                table: "LopHoc",
                keyColumn: "MaLop",
                keyValue: "FTH2021");

            migrationBuilder.DeleteData(
                table: "LopHoc",
                keyColumn: "MaLop",
                keyValue: "FTH2022");

            migrationBuilder.DeleteData(
                table: "LopHoc",
                keyColumn: "MaLop",
                keyValue: "FTH2023");

            migrationBuilder.DeleteData(
                table: "LopHoc",
                keyColumn: "MaLop",
                keyValue: "FTH2024");

            migrationBuilder.DeleteData(
                table: "LopHoc",
                keyColumn: "MaLop",
                keyValue: "FTH2025");

            migrationBuilder.DeleteData(
                table: "LopHoc",
                keyColumn: "MaLop",
                keyValue: "MJM2020");

            migrationBuilder.DeleteData(
                table: "LopHoc",
                keyColumn: "MaLop",
                keyValue: "MJM2021");

            migrationBuilder.DeleteData(
                table: "LopHoc",
                keyColumn: "MaLop",
                keyValue: "MJM2022");

            migrationBuilder.DeleteData(
                table: "LopHoc",
                keyColumn: "MaLop",
                keyValue: "MJM2024");

            migrationBuilder.DeleteData(
                table: "LopHoc",
                keyColumn: "MaLop",
                keyValue: "MJM2025");

            migrationBuilder.DeleteData(
                table: "MonHoc",
                keyColumn: "MaMon",
                keyValue: "CTDL");

            migrationBuilder.DeleteData(
                table: "MonHoc",
                keyColumn: "MaMon",
                keyValue: "NET");

            migrationBuilder.DeleteData(
                table: "NganhHoc",
                keyColumn: "MaNganh",
                keyValue: "ECE");

            migrationBuilder.DeleteData(
                table: "NganhHoc",
                keyColumn: "MaNganh",
                keyValue: "FTH");

            migrationBuilder.DeleteData(
                table: "SinhVien",
                keyColumn: "MaSV",
                keyValue: 23110003);

            migrationBuilder.RenameColumn(
                name: "DiemSo",
                table: "KetQua",
                newName: "DiemTongKet4");

            migrationBuilder.AddColumn<DateTime>(
                name: "HanNhapDiem",
                table: "MonHoc",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "HocKy",
                table: "LopHoc",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "NamHoc",
                table: "LopHoc",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "DiemChu",
                table: "KetQua",
                type: "nvarchar(5)",
                maxLength: 5,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<double>(
                name: "DiemCuoiKy",
                table: "KetQua",
                type: "float",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "DiemGiuaKy",
                table: "KetQua",
                type: "float",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "DiemThuongXuyen",
                table: "KetQua",
                type: "float",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "DiemTongKet10",
                table: "KetQua",
                type: "float",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<int>(
                name: "TrangThai",
                table: "KetQua",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.UpdateData(
                table: "LopHoc",
                keyColumn: "MaLop",
                keyValue: "BCSE2023",
                columns: new[] { "HocKy", "NamHoc", "TenLop" },
                values: new object[] { 1, "2023-2024", "CNTT K1" });

            migrationBuilder.UpdateData(
                table: "LopHoc",
                keyColumn: "MaLop",
                keyValue: "BCSE2024",
                columns: new[] { "HocKy", "NamHoc", "TenLop" },
                values: new object[] { 1, "2024-2025", "CNTT K2" });

            migrationBuilder.UpdateData(
                table: "LopHoc",
                keyColumn: "MaLop",
                keyValue: "MJM2023",
                columns: new[] { "HocKy", "NamHoc", "TenLop" },
                values: new object[] { 1, "2023-2024", "MKT K1" });

            migrationBuilder.UpdateData(
                table: "MonHoc",
                keyColumn: "MaMon",
                keyValue: "AI",
                column: "HanNhapDiem",
                value: new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "MonHoc",
                keyColumn: "MaMon",
                keyValue: "CSDL",
                column: "HanNhapDiem",
                value: new DateTime(2026, 12, 31, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "MonHoc",
                keyColumn: "MaMon",
                keyValue: "OOP",
                column: "HanNhapDiem",
                value: new DateTime(2026, 12, 31, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "NganhHoc",
                keyColumn: "MaNganh",
                keyValue: "BCSE",
                column: "TenNganh",
                value: "Cong nghe thong tin");

            migrationBuilder.UpdateData(
                table: "NganhHoc",
                keyColumn: "MaNganh",
                keyValue: "ESAS",
                column: "TenNganh",
                value: "Ngon ngu Anh");

            migrationBuilder.UpdateData(
                table: "NganhHoc",
                keyColumn: "MaNganh",
                keyValue: "MJM",
                column: "TenNganh",
                value: "Marketing");

            migrationBuilder.UpdateData(
                table: "SinhVien",
                keyColumn: "MaSV",
                keyValue: 23110001,
                columns: new[] { "DiaChi", "Email", "SoDienThoai" },
                values: new object[] { "HN", "a@fate.edu", "09001" });

            migrationBuilder.UpdateData(
                table: "SinhVien",
                keyColumn: "MaSV",
                keyValue: 23110002,
                columns: new[] { "DiaChi", "Email", "SoDienThoai" },
                values: new object[] { "HP", "b@fate.edu", "09002" });

            migrationBuilder.UpdateData(
                table: "UserAccount",
                keyColumn: "UserAccountId",
                keyValue: 1,
                columns: new[] { "PasswordHash", "PasswordSalt" },
                values: new object[] { "123", "" });

            migrationBuilder.UpdateData(
                table: "UserAccount",
                keyColumn: "UserAccountId",
                keyValue: 2,
                columns: new[] { "PasswordHash", "PasswordSalt" },
                values: new object[] { "123", "" });

            migrationBuilder.UpdateData(
                table: "UserAccount",
                keyColumn: "UserAccountId",
                keyValue: 3,
                columns: new[] { "PasswordHash", "PasswordSalt" },
                values: new object[] { "123", "" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "HanNhapDiem",
                table: "MonHoc");

            migrationBuilder.DropColumn(
                name: "HocKy",
                table: "LopHoc");

            migrationBuilder.DropColumn(
                name: "NamHoc",
                table: "LopHoc");

            migrationBuilder.DropColumn(
                name: "DiemChu",
                table: "KetQua");

            migrationBuilder.DropColumn(
                name: "DiemCuoiKy",
                table: "KetQua");

            migrationBuilder.DropColumn(
                name: "DiemGiuaKy",
                table: "KetQua");

            migrationBuilder.DropColumn(
                name: "DiemThuongXuyen",
                table: "KetQua");

            migrationBuilder.DropColumn(
                name: "DiemTongKet10",
                table: "KetQua");

            migrationBuilder.DropColumn(
                name: "TrangThai",
                table: "KetQua");

            migrationBuilder.RenameColumn(
                name: "DiemTongKet4",
                table: "KetQua",
                newName: "DiemSo");

            migrationBuilder.InsertData(
                table: "KetQua",
                columns: new[] { "MaMon", "MaSV", "DiemSo" },
                values: new object[,]
                {
                    { "CSDL", 23110001, 8.5 },
                    { "OOP", 23110001, 7.7999999999999998 },
                    { "CSDL", 23110002, 9.0 }
                });

            migrationBuilder.UpdateData(
                table: "LopHoc",
                keyColumn: "MaLop",
                keyValue: "BCSE2023",
                column: "TenLop",
                value: "BCSE2023");

            migrationBuilder.UpdateData(
                table: "LopHoc",
                keyColumn: "MaLop",
                keyValue: "BCSE2024",
                column: "TenLop",
                value: "BCSE2024");

            migrationBuilder.UpdateData(
                table: "LopHoc",
                keyColumn: "MaLop",
                keyValue: "MJM2023",
                column: "TenLop",
                value: "MJM2023");

            migrationBuilder.InsertData(
                table: "LopHoc",
                columns: new[] { "MaLop", "MaNganh", "TenLop" },
                values: new object[,]
                {
                    { "BCSE2020", "BCSE", "BCSE2020" },
                    { "BCSE2021", "BCSE", "BCSE2021" },
                    { "BCSE2022", "BCSE", "BCSE2022" },
                    { "BCSE2025", "BCSE", "BCSE2025" },
                    { "ESAS2020", "ESAS", "ESAS2020" },
                    { "ESAS2021", "ESAS", "ESAS2021" },
                    { "ESAS2022", "ESAS", "ESAS2022" },
                    { "ESAS2023", "ESAS", "ESAS2023" },
                    { "ESAS2024", "ESAS", "ESAS2024" },
                    { "ESAS2025", "ESAS", "ESAS2025" },
                    { "MJM2020", "MJM", "MJM2020" },
                    { "MJM2021", "MJM", "MJM2021" },
                    { "MJM2022", "MJM", "MJM2022" },
                    { "MJM2024", "MJM", "MJM2024" },
                    { "MJM2025", "MJM", "MJM2025" }
                });

            migrationBuilder.InsertData(
                table: "MonHoc",
                columns: new[] { "MaMon", "SoTinChi", "TenMon" },
                values: new object[,]
                {
                    { "CTDL", 3, "Cau truc du lieu va giai thuat" },
                    { "NET", 3, "Lap trinh .NET" }
                });

            migrationBuilder.UpdateData(
                table: "NganhHoc",
                keyColumn: "MaNganh",
                keyValue: "BCSE",
                column: "TenNganh",
                value: "BCSE");

            migrationBuilder.UpdateData(
                table: "NganhHoc",
                keyColumn: "MaNganh",
                keyValue: "ESAS",
                column: "TenNganh",
                value: "ESAS");

            migrationBuilder.UpdateData(
                table: "NganhHoc",
                keyColumn: "MaNganh",
                keyValue: "MJM",
                column: "TenNganh",
                value: "MJM");

            migrationBuilder.InsertData(
                table: "NganhHoc",
                columns: new[] { "MaNganh", "TenNganh" },
                values: new object[,]
                {
                    { "ECE", "ECE" },
                    { "FTH", "FTH" }
                });

            migrationBuilder.UpdateData(
                table: "SinhVien",
                keyColumn: "MaSV",
                keyValue: 23110001,
                columns: new[] { "DiaChi", "Email", "SoDienThoai" },
                values: new object[] { "Ha Noi", "a23110001@fate.edu", "0900000001" });

            migrationBuilder.UpdateData(
                table: "SinhVien",
                keyColumn: "MaSV",
                keyValue: 23110002,
                columns: new[] { "DiaChi", "Email", "SoDienThoai" },
                values: new object[] { "Hai Phong", "b23110002@fate.edu", "0900000002" });

            migrationBuilder.InsertData(
                table: "SinhVien",
                columns: new[] { "MaSV", "DiaChi", "Email", "GioiTinh", "HoTen", "MaLop", "NgaySinh", "SoDienThoai" },
                values: new object[] { 23110003, "Da Nang", "c23110003@fate.edu", "Nam", "Le Van C", "MJM2023", new DateTime(2004, 3, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "0900000003" });

            migrationBuilder.UpdateData(
                table: "UserAccount",
                keyColumn: "UserAccountId",
                keyValue: 1,
                columns: new[] { "PasswordHash", "PasswordSalt" },
                values: new object[] { "D5xqA+LV34c7zLzYOa1LYFyH91bIdi5nEYd372ruFNU=", "AAAAAAAAAAAAAAAAAAAAAA==" });

            migrationBuilder.UpdateData(
                table: "UserAccount",
                keyColumn: "UserAccountId",
                keyValue: 2,
                columns: new[] { "PasswordHash", "PasswordSalt" },
                values: new object[] { "e96TEagHZUbofi4FqRR66YMRu19RlcupdHIcFKfyG5M=", "AQEBAQEBAQEBAQEBAQEBAQ==" });

            migrationBuilder.UpdateData(
                table: "UserAccount",
                keyColumn: "UserAccountId",
                keyValue: 3,
                columns: new[] { "PasswordHash", "PasswordSalt" },
                values: new object[] { "rLBY+AyHQ/MDhNoTr7qSgYQMiL4NfwGQaIkcPIM5a1U=", "AgICAgICAgICAgICAgICAg==" });

            migrationBuilder.InsertData(
                table: "KetQua",
                columns: new[] { "MaMon", "MaSV", "DiemSo" },
                values: new object[] { "NET", 23110003, 8.0 });

            migrationBuilder.InsertData(
                table: "LopHoc",
                columns: new[] { "MaLop", "MaNganh", "TenLop" },
                values: new object[,]
                {
                    { "ECE2020", "ECE", "ECE2020" },
                    { "ECE2021", "ECE", "ECE2021" },
                    { "ECE2022", "ECE", "ECE2022" },
                    { "ECE2023", "ECE", "ECE2023" },
                    { "ECE2024", "ECE", "ECE2024" },
                    { "ECE2025", "ECE", "ECE2025" },
                    { "FTH2020", "FTH", "FTH2020" },
                    { "FTH2021", "FTH", "FTH2021" },
                    { "FTH2022", "FTH", "FTH2022" },
                    { "FTH2023", "FTH", "FTH2023" },
                    { "FTH2024", "FTH", "FTH2024" },
                    { "FTH2025", "FTH", "FTH2025" }
                });
        }
    }
}
