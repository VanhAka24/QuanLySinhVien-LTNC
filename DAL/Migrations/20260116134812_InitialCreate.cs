using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "SinhVien",
                keyColumn: "MaSV",
                keyValue: 23110001);

            migrationBuilder.DeleteData(
                table: "SinhVien",
                keyColumn: "MaSV",
                keyValue: 23110002);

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
                columns: new[] { "MaLop", "HocKy", "MaNganh", "NamHoc", "TenLop" },
                values: new object[,]
                {
                    { "BCSE2020", 1, "BCSE", "2020-2021", "BCSE2020" },
                    { "BCSE2021", 1, "BCSE", "2021-2022", "BCSE2021" },
                    { "BCSE2022", 1, "BCSE", "2022-2023", "BCSE2022" },
                    { "BCSE2025", 1, "BCSE", "2025-2026", "BCSE2025" },
                    { "ESAS2020", 1, "ESAS", "2020-2021", "ESAS2020" },
                    { "ESAS2021", 1, "ESAS", "2021-2022", "ESAS2021" },
                    { "ESAS2022", 1, "ESAS", "2022-2023", "ESAS2022" },
                    { "ESAS2023", 1, "ESAS", "2023-2024", "ESAS2023" },
                    { "ESAS2024", 1, "ESAS", "2024-2025", "ESAS2024" },
                    { "ESAS2025", 1, "ESAS", "2025-2026", "ESAS2025" },
                    { "MJM2020", 1, "MJM", "2020-2021", "MJM2020" },
                    { "MJM2021", 1, "MJM", "2021-2022", "MJM2021" },
                    { "MJM2022", 1, "MJM", "2022-2023", "MJM2022" },
                    { "MJM2024", 1, "MJM", "2024-2025", "MJM2024" },
                    { "MJM2025", 1, "MJM", "2025-2026", "MJM2025" }
                });

            migrationBuilder.InsertData(
                table: "MonHoc",
                columns: new[] { "MaMon", "HanNhapDiem", "SoTinChi", "TenMon" },
                values: new object[] { "NET", new DateTime(2026, 12, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, "Lap trinh .NET" });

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

            migrationBuilder.InsertData(
                table: "SinhVien",
                columns: new[] { "MaSV", "DiaChi", "Email", "GioiTinh", "HoTen", "MaLop", "NgaySinh", "SoDienThoai" },
                values: new object[,]
                {
                    { 231101, "HCM", "d@fate.edu", "Nam", "Pham Van D", "BCSE2023", new DateTime(2005, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "0904" },
                    { 232101, "HN", "e@fate.edu", "Nữ", "Hoang Thi E", "MJM2023", new DateTime(2005, 2, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "0905" }
                });

            migrationBuilder.UpdateData(
                table: "UserAccount",
                keyColumn: "UserAccountId",
                keyValue: 1,
                column: "FullName",
                value: "Admin");

            migrationBuilder.InsertData(
                table: "LopHoc",
                columns: new[] { "MaLop", "HocKy", "MaNganh", "NamHoc", "TenLop" },
                values: new object[,]
                {
                    { "ECE2020", 1, "ECE", "2020-2021", "ECE2020" },
                    { "ECE2021", 1, "ECE", "2021-2022", "ECE2021" },
                    { "ECE2022", 1, "ECE", "2022-2023", "ECE2022" },
                    { "ECE2023", 1, "ECE", "2023-2024", "ECE2023" },
                    { "ECE2024", 1, "ECE", "2024-2025", "ECE2024" },
                    { "ECE2025", 1, "ECE", "2025-2026", "ECE2025" },
                    { "FTH2020", 1, "FTH", "2020-2021", "FTH2020" },
                    { "FTH2021", 1, "FTH", "2021-2022", "FTH2021" },
                    { "FTH2022", 1, "FTH", "2022-2023", "FTH2022" },
                    { "FTH2023", 1, "FTH", "2023-2024", "FTH2023" },
                    { "FTH2024", 1, "FTH", "2024-2025", "FTH2024" },
                    { "FTH2025", 1, "FTH", "2025-2026", "FTH2025" }
                });

            migrationBuilder.InsertData(
                table: "SinhVien",
                columns: new[] { "MaSV", "DiaChi", "Email", "GioiTinh", "HoTen", "MaLop", "NgaySinh", "SoDienThoai" },
                values: new object[,]
                {
                    { 201101, "HN", "a@fate.edu", "Nam", "Nguyen Van A", "BCSE2020", new DateTime(2002, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "0901" },
                    { 211101, "HP", "b@fate.edu", "Nam", "Tran Van B", "BCSE2021", new DateTime(2003, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "0902" },
                    { 221101, "DN", "c@fate.edu", "Nữ", "Le Thi C", "BCSE2022", new DateTime(2004, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "0903" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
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
                keyValue: "NET");

            migrationBuilder.DeleteData(
                table: "SinhVien",
                keyColumn: "MaSV",
                keyValue: 201101);

            migrationBuilder.DeleteData(
                table: "SinhVien",
                keyColumn: "MaSV",
                keyValue: 211101);

            migrationBuilder.DeleteData(
                table: "SinhVien",
                keyColumn: "MaSV",
                keyValue: 221101);

            migrationBuilder.DeleteData(
                table: "SinhVien",
                keyColumn: "MaSV",
                keyValue: 231101);

            migrationBuilder.DeleteData(
                table: "SinhVien",
                keyColumn: "MaSV",
                keyValue: 232101);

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
                table: "NganhHoc",
                keyColumn: "MaNganh",
                keyValue: "ECE");

            migrationBuilder.DeleteData(
                table: "NganhHoc",
                keyColumn: "MaNganh",
                keyValue: "FTH");

            migrationBuilder.UpdateData(
                table: "LopHoc",
                keyColumn: "MaLop",
                keyValue: "BCSE2023",
                column: "TenLop",
                value: "CNTT K1");

            migrationBuilder.UpdateData(
                table: "LopHoc",
                keyColumn: "MaLop",
                keyValue: "BCSE2024",
                column: "TenLop",
                value: "CNTT K2");

            migrationBuilder.UpdateData(
                table: "LopHoc",
                keyColumn: "MaLop",
                keyValue: "MJM2023",
                column: "TenLop",
                value: "MKT K1");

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

            migrationBuilder.InsertData(
                table: "SinhVien",
                columns: new[] { "MaSV", "DiaChi", "Email", "GioiTinh", "HoTen", "MaLop", "NgaySinh", "SoDienThoai" },
                values: new object[,]
                {
                    { 23110001, "HN", "a@fate.edu", "Nam", "Nguyen Van A", "BCSE2023", new DateTime(2004, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "09001" },
                    { 23110002, "HP", "b@fate.edu", "Nữ", "Tran Thi B", "BCSE2023", new DateTime(2004, 6, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "09002" }
                });

            migrationBuilder.UpdateData(
                table: "UserAccount",
                keyColumn: "UserAccountId",
                keyValue: 1,
                column: "FullName",
                value: "Administrator");
        }
    }
}
