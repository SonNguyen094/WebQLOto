using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace TKW.Models
{
    public class DashboardViewModel
    {
        public int TongXe { get; set; }
        public int TinChoDuyet { get; set; }
        public int TongNguoiDung { get; set; }
        public int TongDanhMuc { get; set; }
        public decimal TongDoanhThu { get; set; }
        public int TongNhanVien { get; set; }

        // Thống kê theo loại xe
        public List<string> LoaiXe { get; set; }
        public List<int> SoLuongTheoLoai { get; set; }

        // Thống kê theo hãng xe
        public List<string> HangXe { get; set; }
        public List<int> SoLuongTheoHang { get; set; }

        // Hoạt động gần đây
        public List<string> HoatDongNhanVien { get; set; }
        public List<DateTime> NgayHoatDong { get; set; } = new List<DateTime>();

        // Liên hệ mới
        public int LienHeMoi { get; set; }

        // Xe được yêu thích nhiều
        public List<string> XeYeuThich { get; set; }
        public List<int> LuotYeuThich { get; set; }
        public List<XeViewModel> XeGanDay { get; set; }
        public List<DoanhThuTheoQuy> DoanhThuTheoQuy { get; set; }
        public List<DoanhThuTheoNam> DoanhThuTheoNam { get; set; }
    }
}