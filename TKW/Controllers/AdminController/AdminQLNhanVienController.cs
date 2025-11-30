using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Web;
using System.Web.Helpers;
using System.Web.Mvc;
using TKW.Models;

namespace TKW.Controllers
{
    public class AdminQLNhanVienController : Controller
    {
        // GET: AdminQLNhanVien
        WebsiteMuaBanOtoDBEntities db = new WebsiteMuaBanOtoDBEntities();
        public ActionResult Index()
        {
            var sellers = db.NguoiDungs.Where(u => u.VaiTro == "Seller").ToList();
            return View(sellers);
        }
        // GET: AdminNhanVien/Create (Tạo mới nhân viên)
        public ActionResult Create()
        {
            return View();
        }
        // POST: AdminQLNhanVien/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(NguoiDung model)
        {
            if (ModelState.IsValid)
            {
                // Kiểm tra xem email đã tồn tại chưa
                var existingUser = db.NguoiDungs.SingleOrDefault(u => u.Email == model.Email);
                if (existingUser != null)
                {
                    ModelState.AddModelError("Email", "Email này đã tồn tại.");
                    return View(model);
                }

                // Tạo mã nhân viên tự động (ví dụ: NV0001)
                var idNguoiDung = "ND" + (db.NguoiDungs.Count() + 1).ToString("D4");
                model.IdNguoiDung = idNguoiDung;

                // Thêm nhân viên vào cơ sở dữ liệu
                db.NguoiDungs.Add(model);
                db.SaveChanges();

                TempData["Success"] = "Nhân viên đã được thêm thành công!";
                return RedirectToAction("Index", "AdminQLNhanVien");
            }
            return View(model);
        }
        // ===== Chỉnh sửa nhân viên =====
        public ActionResult Edit(string id)
        {
            // Tìm nhân viên theo IdNguoiDung
            var nguoiDung = db.NguoiDungs.Find(id);

            // Kiểm tra nếu không tìm thấy nhân viên hoặc không phải Seller, trả về lỗi 404
            if (nguoiDung == null || nguoiDung.VaiTro != "Seller")
            {
                TempData["Error"] = "Không tìm thấy nhân viên với ID " + id;
                return RedirectToAction("Index", "AdminQLNhanVien");  // Quay lại trang danh sách
            }

            // Trả về view để chỉnh sửa thông tin nhân viên
            return View(nguoiDung);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(NguoiDung model)
        {
            if (ModelState.IsValid)
            {
                var nguoiDung = db.NguoiDungs.Find(model.IdNguoiDung);  // Dùng model.IdNguoiDung để tìm nhân viên

                // Kiểm tra nếu không tìm thấy nhân viên hoặc không phải Seller
                if (nguoiDung == null || nguoiDung.VaiTro != "Seller")
                {
                    TempData["Error"] = "Không tìm thấy nhân viên với ID " + model.IdNguoiDung;
                    return RedirectToAction("Index", "AdminQLNhanVien");  // Quay lại trang danh sách
                }

                // Cập nhật thông tin nhân viên
                nguoiDung.HoTen = model.HoTen;
                nguoiDung.Email = model.Email;
                nguoiDung.DienThoai = model.DienThoai;
                nguoiDung.DiaChi = model.DiaChi;

                // Cập nhật mật khẩu nếu người dùng có thay đổi
                if (!string.IsNullOrEmpty(model.MatKhau))
                {
                    nguoiDung.MatKhau = model.MatKhau;  // Lưu mật khẩu mới
                }

                // Lưu thay đổi vào cơ sở dữ liệu
                db.SaveChanges();

                // Thông báo thành công và chuyển hướng về danh sách nhân viên
                TempData["Success"] = "Cập nhật thông tin nhân viên thành công!";
                return RedirectToAction("Index", "AdminQLNhanVien");
            }

            // Nếu có lỗi trong việc xác thực dữ liệu, trả về lại view để sửa
            return View(model);
        }

        public ActionResult Delete(string id)
        {
            // Kiểm tra nếu id là null hoặc rỗng
            if (string.IsNullOrEmpty(id))
            {
                TempData["Error"] = "Id nhân viên không hợp lệ!";
                return RedirectToAction("Index");
            }

            // Tìm nhân viên trong cơ sở dữ liệu bằng IdNguoiDung
            var nhanVien = db.NguoiDungs.SingleOrDefault(n => n.IdNguoiDung == id);

            if (nhanVien == null)
            {
                TempData["Error"] = "Không tìm thấy nhân viên để xóa!";
                return RedirectToAction("Index");
            }

            // Trả về view xóa để xác nhận
            return View(nhanVien);
        }

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(string id)
        {
            try
            {
                var nhanVien = db.NguoiDungs.SingleOrDefault(n => n.IdNguoiDung == id);

                // Nếu tìm thấy nhân viên thì xóa
                if (nhanVien != null)
                {
                    db.NguoiDungs.Remove(nhanVien);
                    db.SaveChanges();
                    TempData["Success"] = "Xóa nhân viên thành công!";
                }
                else
                {
                    TempData["Error"] = "Không tìm thấy nhân viên để xóa!";
                }
            }
            catch (Exception ex)
            {
                // Xử lý lỗi
                TempData["Error"] = "Lỗi khi xóa nhân viên: " + ex.Message;
            }

            return RedirectToAction("Index");
        }


        // GET: AdminNhanVien/Details/5 (Xem chi tiết nhân viên)
        public ActionResult Details(string id)
        {
            var seller = db.NguoiDungs.Find(id);
            if (seller == null || seller.VaiTro != "Seller")
            {
                return HttpNotFound();
            }

            return View(seller);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}