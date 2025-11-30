using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using TKW.Models;

namespace TKW.Controllers
{
    public class AdminXeController : Controller
    {
        // GET: AdminXe
        WebsiteMuaBanOtoDBEntities db = new WebsiteMuaBanOtoDBEntities();
        // ===== Danh sách xe cần duyệt =====
        public ActionResult TinChoDuyet()
        {
            var tinChoDuyet = db.Xes
                .Where(x => x.TrangThaiTin == "Chờ duyệt")
                .OrderByDescending(x => x.NgayDang)
                .ToList();
            return View(tinChoDuyet);
        }

        // ===== Duyệt tin xe =====
        [HttpPost]
        public ActionResult DuyetTin(string id)
        {
            var xe = db.Xes.Find(id);
            if (xe != null)
            {
                // Thay đổi trạng thái tin xe thành "Đã duyệt"
                xe.TrangThaiTin = "Đã duyệt";
                db.SaveChanges();

                // Cập nhật danh sách xe đã duyệt cho Dashboard
                var hoatDongXe = db.Xes
                    .Where(x => x.TrangThaiTin == "Đã duyệt")
                    .OrderByDescending(x => x.NgayDang)
                    .Take(10)
                    .Select(x => new XeViewModel
                    {
                        IdXe = x.IdXe,
                        TieuDe = x.TieuDe,
                        TenDanhMuc = x.DanhMucXe.TenDanhMuc,
                        TenHangXe = x.HangXe.TenHang,
                        Gia = x.Gia,
                        TrangThaiTin = x.TrangThaiTin,
                        NgayDang = x.NgayDang ?? DateTime.MinValue,
                        TenNguoiDang = x.NguoiDung.HoTen
                    })
                    .ToList();

                // Lưu vào TempData để truyền sang Dashboard
                TempData["XeGanDay"] = hoatDongXe;

                TempData["Success"] = "Duyệt tin thành công!";
            }
            else
            {
                TempData["Error"] = "Không tìm thấy tin đăng.";
            }

            // Quay lại trang danh sách tin chờ duyệt
            return RedirectToAction("TinChoDuyet");
        }

        // ===== Khóa tin xe =====
        [HttpPost]
        public ActionResult KhoaTin(string id)
        {
            var xe = db.Xes.Find(id);
            if (xe != null)
            {
                xe.TrangThaiTin = "Bị khóa";
                db.SaveChanges();
                TempData["Success"] = "Khóa tin thành công!";
            }
            return RedirectToAction("TinChoDuyet");
        }

        // ===== Dashboard hoạt động đăng bán xe =====
        public ActionResult Dashboard()
        {
            var model = new DashboardViewModel();

            // Nếu có dữ liệu xe vừa duyệt, lấy từ TempData
            if (TempData["XeGanDay"] != null)
            {
                model.XeGanDay = (List<XeViewModel>)TempData["XeGanDay"];
            }
            else
            {
                // Nếu không có, lấy 10 tin xe mới nhất
                var hoatDongXe = db.Xes
                    .Where(x => x.TrangThaiTin == "Đã duyệt")
                    .OrderByDescending(x => x.NgayDang)
                    .Take(10)
                    .Select(x => new XeViewModel
                    {
                        IdXe = x.IdXe,
                        TieuDe = x.TieuDe,
                        TenDanhMuc = x.DanhMucXe.TenDanhMuc,
                        TenHangXe = x.HangXe.TenHang,
                        Gia = x.Gia,
                        TrangThaiTin = x.TrangThaiTin,
                        NgayDang = x.NgayDang ?? DateTime.MinValue,
                        TenNguoiDang = x.NguoiDung.HoTen
                    })
                    .ToList();

                model.XeGanDay = hoatDongXe;
            }

            return View(model);
        }


        // ===== Danh sách các xe =====
        public ActionResult DanhSachXe()
        {
            // Lấy danh sách xe từ cơ sở dữ liệu với các thông tin liên quan
            var danhSachXe = db.Xes
                .Join(db.DanhMucXes, x => x.IdDanhMuc, dm => dm.IdDanhMuc, (x, dm) => new { x, dm })
                .Join(db.HangXes, combined => combined.x.IdHangXe, hx => hx.IdHangXe, (combined, hx) => new { combined.x, combined.dm, hx })
                .Join(db.NguoiDungs, combined => combined.x.IdNguoiBan, nd => nd.IdNguoiDung, (combined, nd) => new XeViewModel
                {
                    IdXe = combined.x.IdXe,
                    TieuDe = combined.x.TieuDe,
                    Gia = combined.x.Gia,
                    NamSX = combined.x.NamSX,
                    SoKM = combined.x.SoKM,
                    HopSo = combined.x.HopSo,
                    NhienLieu = combined.x.NhienLieu,
                    MauSac = combined.x.MauSac,
                    DongCo = combined.x.DongCo,
                    CongSuat = combined.x.CongSuat,
                    KichThuoc = combined.x.KichThuoc,
                    XuatXu = combined.x.XuatXu,
                    MoTaNgan = combined.x.MoTaNgan,
                    MoTaChiTiet = combined.x.MoTaChiTiet,
                    DiaDiem = combined.x.DiaDiem,
                    TrangThaiTin = combined.x.TrangThaiTin,
                    NgayDang = combined.x.NgayDang ?? DateTime.MinValue,
                    TenDanhMuc = combined.dm.TenDanhMuc,
                    TenHangXe = combined.hx.TenHang,
                    TenNguoiDang = nd.HoTen
                })
                .OrderByDescending(x => x.NgayDang)
                .ToList();

            return View(danhSachXe);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}