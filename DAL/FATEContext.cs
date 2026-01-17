using System;
using System.Configuration;
using Entity;
using Microsoft.EntityFrameworkCore;

namespace DAL
{
    public class FATEContext : DbContext
    {
        public FATEContext() { }
        public FATEContext(DbContextOptions<FATEContext> options) : base(options) { }

        public virtual DbSet<SinhVien> SinhViens { get; set; }
        public virtual DbSet<NganhHoc> NganhHocs { get; set; }
        public virtual DbSet<LopHoc> LopHocs { get; set; }
        public virtual DbSet<MonHoc> MonHocs { get; set; }
        public virtual DbSet<KetQua> KetQuas { get; set; }
        public virtual DbSet<UserAccount> UserAccounts { get; set; }
        public virtual DbSet<Role> Roles { get; set; }
        public virtual DbSet<UserRole> UserRoles { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (optionsBuilder.IsConfigured) return;
            var conn = ConfigurationManager.ConnectionStrings["FateDbConnectionString"]?.ConnectionString;
            if (string.IsNullOrWhiteSpace(conn))
                throw new InvalidOperationException("Missing connection string 'FateDbConnectionString'.");
            optionsBuilder.UseSqlServer(conn);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<NganhHoc>().HasKey(x => x.MaNganh);
            modelBuilder.Entity<LopHoc>().HasKey(x => x.MaLop);
            modelBuilder.Entity<LopHoc>().HasOne(x => x.NganhHoc).WithMany(x => x.LopHocs).HasForeignKey(x => x.MaNganh).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<SinhVien>().HasKey(x => x.MaSV);
            modelBuilder.Entity<SinhVien>().HasOne(x => x.LopHoc).WithMany(x => x.SinhViens).HasForeignKey(x => x.MaLop).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<MonHoc>().HasKey(x => x.MaMon);
            modelBuilder.Entity<KetQua>().HasKey(x => new { x.MaSV, x.MaMon });
            modelBuilder.Entity<KetQua>().HasOne(x => x.SinhVien).WithMany().HasForeignKey(x => x.MaSV).OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<KetQua>().HasOne(x => x.MonHoc).WithMany(x => x.KetQuas).HasForeignKey(x => x.MaMon).OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<UserAccount>().HasKey(x => x.UserAccountId);
            modelBuilder.Entity<Role>().HasKey(x => x.RoleId);
            modelBuilder.Entity<UserRole>().HasKey(x => new { x.UserAccountId, x.RoleId });
            modelBuilder.Entity<UserRole>().HasOne(x => x.UserAccount).WithMany(x => x.UserRoles).HasForeignKey(x => x.UserAccountId).OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<UserRole>().HasOne(x => x.Role).WithMany(x => x.UserRoles).HasForeignKey(x => x.RoleId).OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<NganhHoc>().HasData(
                new NganhHoc { MaNganh = "BCSE", TenNganh = "BCSE" },
                new NganhHoc { MaNganh = "MJM", TenNganh = "MJM" },
                new NganhHoc { MaNganh = "ESAS", TenNganh = "ESAS" },
                new NganhHoc { MaNganh = "FTH", TenNganh = "FTH" },
                new NganhHoc { MaNganh = "ECE", TenNganh = "ECE" }
            );

            modelBuilder.Entity<LopHoc>().HasData(
                new LopHoc { MaLop = "BCSE2020", TenLop = "BCSE2020", MaNganh = "BCSE", NamHoc = "2020-2021", HocKy = 1 },
                new LopHoc { MaLop = "BCSE2021", TenLop = "BCSE2021", MaNganh = "BCSE", NamHoc = "2021-2022", HocKy = 1 },
                new LopHoc { MaLop = "BCSE2022", TenLop = "BCSE2022", MaNganh = "BCSE", NamHoc = "2022-2023", HocKy = 1 },
                new LopHoc { MaLop = "BCSE2023", TenLop = "BCSE2023", MaNganh = "BCSE", NamHoc = "2023-2024", HocKy = 1 },
                new LopHoc { MaLop = "BCSE2024", TenLop = "BCSE2024", MaNganh = "BCSE", NamHoc = "2024-2025", HocKy = 1 },
                new LopHoc { MaLop = "BCSE2025", TenLop = "BCSE2025", MaNganh = "BCSE", NamHoc = "2025-2026", HocKy = 1 },

                new LopHoc { MaLop = "MJM2020", TenLop = "MJM2020", MaNganh = "MJM", NamHoc = "2020-2021", HocKy = 1 },
                new LopHoc { MaLop = "MJM2021", TenLop = "MJM2021", MaNganh = "MJM", NamHoc = "2021-2022", HocKy = 1 },
                new LopHoc { MaLop = "MJM2022", TenLop = "MJM2022", MaNganh = "MJM", NamHoc = "2022-2023", HocKy = 1 },
                new LopHoc { MaLop = "MJM2023", TenLop = "MJM2023", MaNganh = "MJM", NamHoc = "2023-2024", HocKy = 1 },
                new LopHoc { MaLop = "MJM2024", TenLop = "MJM2024", MaNganh = "MJM", NamHoc = "2024-2025", HocKy = 1 },
                new LopHoc { MaLop = "MJM2025", TenLop = "MJM2025", MaNganh = "MJM", NamHoc = "2025-2026", HocKy = 1 },

                new LopHoc { MaLop = "ESAS2020", TenLop = "ESAS2020", MaNganh = "ESAS", NamHoc = "2020-2021", HocKy = 1 },
                new LopHoc { MaLop = "ESAS2021", TenLop = "ESAS2021", MaNganh = "ESAS", NamHoc = "2021-2022", HocKy = 1 },
                new LopHoc { MaLop = "ESAS2022", TenLop = "ESAS2022", MaNganh = "ESAS", NamHoc = "2022-2023", HocKy = 1 },
                new LopHoc { MaLop = "ESAS2023", TenLop = "ESAS2023", MaNganh = "ESAS", NamHoc = "2023-2024", HocKy = 1 },
                new LopHoc { MaLop = "ESAS2024", TenLop = "ESAS2024", MaNganh = "ESAS", NamHoc = "2024-2025", HocKy = 1 },
                new LopHoc { MaLop = "ESAS2025", TenLop = "ESAS2025", MaNganh = "ESAS", NamHoc = "2025-2026", HocKy = 1 },

                new LopHoc { MaLop = "FTH2020", TenLop = "FTH2020", MaNganh = "FTH", NamHoc = "2020-2021", HocKy = 1 },
                new LopHoc { MaLop = "FTH2021", TenLop = "FTH2021", MaNganh = "FTH", NamHoc = "2021-2022", HocKy = 1 },
                new LopHoc { MaLop = "FTH2022", TenLop = "FTH2022", MaNganh = "FTH", NamHoc = "2022-2023", HocKy = 1 },
                new LopHoc { MaLop = "FTH2023", TenLop = "FTH2023", MaNganh = "FTH", NamHoc = "2023-2024", HocKy = 1 },
                new LopHoc { MaLop = "FTH2024", TenLop = "FTH2024", MaNganh = "FTH", NamHoc = "2024-2025", HocKy = 1 },
                new LopHoc { MaLop = "FTH2025", TenLop = "FTH2025", MaNganh = "FTH", NamHoc = "2025-2026", HocKy = 1 },

                new LopHoc { MaLop = "ECE2020", TenLop = "ECE2020", MaNganh = "ECE", NamHoc = "2020-2021", HocKy = 1 },
                new LopHoc { MaLop = "ECE2021", TenLop = "ECE2021", MaNganh = "ECE", NamHoc = "2021-2022", HocKy = 1 },
                new LopHoc { MaLop = "ECE2022", TenLop = "ECE2022", MaNganh = "ECE", NamHoc = "2022-2023", HocKy = 1 },
                new LopHoc { MaLop = "ECE2023", TenLop = "ECE2023", MaNganh = "ECE", NamHoc = "2023-2024", HocKy = 1 },
                new LopHoc { MaLop = "ECE2024", TenLop = "ECE2024", MaNganh = "ECE", NamHoc = "2024-2025", HocKy = 1 },
                new LopHoc { MaLop = "ECE2025", TenLop = "ECE2025", MaNganh = "ECE", NamHoc = "2025-2026", HocKy = 1 }
            );

            modelBuilder.Entity<MonHoc>().HasData(
                new MonHoc { MaMon = "CSDL", TenMon = "Co so du lieu", SoTinChi = 3, HanNhapDiem = new DateTime(2026, 12, 31) },
                new MonHoc { MaMon = "OOP", TenMon = "Lap trinh huong doi tuong", SoTinChi = 3, HanNhapDiem = new DateTime(2026, 12, 31) },
                new MonHoc { MaMon = "AI", TenMon = "Tri tue nhan tao", SoTinChi = 3, HanNhapDiem = new DateTime(2024, 1, 1) },
                new MonHoc { MaMon = "NET", TenMon = "Lap trinh .NET", SoTinChi = 3, HanNhapDiem = new DateTime(2026, 12, 31) }
            );

            modelBuilder.Entity<SinhVien>().HasData(
                new SinhVien { MaSV = 201101, HoTen = "Nguyen Van A", NgaySinh = new DateTime(2002, 1, 1), GioiTinh = "Nam", MaLop = "BCSE2020", SoDienThoai = "0901", Email = "a@fate.edu", DiaChi = "HN" },
                new SinhVien { MaSV = 211101, HoTen = "Tran Van B", NgaySinh = new DateTime(2003, 1, 1), GioiTinh = "Nam", MaLop = "BCSE2021", SoDienThoai = "0902", Email = "b@fate.edu", DiaChi = "HP" },
                new SinhVien { MaSV = 221101, HoTen = "Le Thi C", NgaySinh = new DateTime(2004, 1, 1), GioiTinh = "Nữ", MaLop = "BCSE2022", SoDienThoai = "0903", Email = "c@fate.edu", DiaChi = "DN" },
                new SinhVien { MaSV = 231101, HoTen = "Pham Van D", NgaySinh = new DateTime(2005, 1, 1), GioiTinh = "Nam", MaLop = "BCSE2023", SoDienThoai = "0904", Email = "d@fate.edu", DiaChi = "HCM" },
                new SinhVien { MaSV = 232101, HoTen = "Hoang Thi E", NgaySinh = new DateTime(2005, 2, 2), GioiTinh = "Nữ", MaLop = "MJM2023", SoDienThoai = "0905", Email = "e@fate.edu", DiaChi = "HN" }
            );

            modelBuilder.Entity<Role>().HasData(new Role { RoleId = 1, RoleName = "Admin" }, new Role { RoleId = 2, RoleName = "Teacher" }, new Role { RoleId = 3, RoleName = "Viewer" });
            modelBuilder.Entity<UserAccount>().HasData(
                new UserAccount { UserAccountId = 1, Username = "admin", PasswordHash = "123", PasswordSalt = "", FullName = "Admin", IsActive = true },
                new UserAccount { UserAccountId = 2, Username = "teacher", PasswordHash = "123", PasswordSalt = "", FullName = "Teacher", IsActive = true },
                new UserAccount { UserAccountId = 3, Username = "viewer", PasswordHash = "123", PasswordSalt = "", FullName = "Viewer", IsActive = true }
            );
            modelBuilder.Entity<UserRole>().HasData(new UserRole { UserAccountId = 1, RoleId = 1 }, new UserRole { UserAccountId = 2, RoleId = 2 }, new UserRole { UserAccountId = 3, RoleId = 3 });

            base.OnModelCreating(modelBuilder);
        }
    }
}