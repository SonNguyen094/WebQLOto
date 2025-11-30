using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using TKW.Models;

namespace TKW.Controllers
{
    public class AdminTrangChuController : Controller
    {
        WebsiteMuaBanOtoDBEntities db = new WebsiteMuaBanOtoDBEntities();
        // GET: AdminTrangChu
        public ActionResult Index()
        {
            var model = new DashboardViewModel();

            // Tổng xe
            model.TongXe = db.Xes.Count();
            model.TinChoDuyet = db.Xes.Count(x => x.TrangThaiTin == "Chờ duyệt");

            // Tổng người dùng & nhân viên
            model.TongNguoiDung = db.NguoiDungs.Count();
            model.TongNhanVien = db.NguoiDungs.Count(u => u.VaiTro == "Seller");

            // Tổng danh mục
            model.TongDanhMuc = db.DanhMucXes.Count();

            // Tổng doanh thu (xe đã bán)
            model.TongDoanhThu = db.Xes
                .Where(x => x.TrangThaiTin == "Đã bán")
                .Sum(x => (decimal?)x.Gia) ?? 0;

            // Thống kê theo loại xe
            model.LoaiXe = db.DanhMucXes.Select(d => d.TenDanhMuc).ToList();
            model.SoLuongTheoLoai = db.DanhMucXes
                .Select(d => db.Xes.Count(x => x.IdDanhMuc == d.IdDanhMuc))
                .ToList();

            // Thống kê theo hãng xe
            model.HangXe = db.HangXes.Select(h => h.TenHang).ToList();
            model.SoLuongTheoHang = db.HangXes
                .Select(h => db.Xes.Count(x => x.IdHangXe == h.IdHangXe))
                .ToList();

            // Hoạt động gần đây (5 lần login)
            model.NgayHoatDong = db.LichSuDangNhaps
                .OrderByDescending(l => l.ThoiGian)
                .Take(5)
                .Select(l => l.ThoiGian ?? DateTime.MinValue)
                .ToList();

            model.HoatDongNhanVien = db.LichSuDangNhaps
                .OrderByDescending(l => l.ThoiGian)
                .Take(5)
                .Select(l => l.NguoiDung.HoTen)
                .ToList();

            // Liên hệ mới
            model.LienHeMoi = db.LienHes.Count(l => l.NgayGui >= DateTime.Today);

            // Xe được yêu thích nhiều
            model.XeYeuThich = db.Xes.Select(x => x.TieuDe).ToList();
            model.LuotYeuThich = db.Xes
                .Select(x => db.YeuThiches.Count(y => y.IdXe == x.IdXe))
                .ToList();

            return View(model);
        }
    }
}