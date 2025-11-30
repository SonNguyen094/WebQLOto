using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace TKW.Models
{
    public class XeViewModel
    {
        public string IdXe { get; set; }
        public string TieuDe { get; set; }
        public string TenDanhMuc { get; set; }
        public string TenHangXe { get; set; }
        public decimal Gia { get; set; }
        public string TrangThaiTin { get; set; }
        public DateTime NgayDang { get; set; }
        public string TenNguoiDang { get; set; }

        // Thêm các thuộc tính chi tiết khác
        public int? NamSX { get; set; }
        public int? SoKM { get; set; }
        public string HopSo { get; set; }
        public string NhienLieu { get; set; }
        public string MauSac { get; set; }
        public string DongCo { get; set; }
        public string CongSuat { get; set; }
        public string KichThuoc { get; set; }
        public string XuatXu { get; set; }
        public string MoTaNgan { get; set; }
        public string MoTaChiTiet { get; set; }
        public string DiaDiem { get; set; }
    }
}