using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using TKW.Models;

namespace TKW.Controllers
{
    public class AdminDanhMucController : Controller
    {
        // GET: AdminDanhMuc
        // ===== DANH SÁCH DANH MỤC =====
        WebsiteMuaBanOtoDBEntities db = new WebsiteMuaBanOtoDBEntities();
        public ActionResult Index()
        {
            var danhMucs = db.DanhMucXes.ToList();
            return View(danhMucs);
        }

        // ===== THÊM DANH MỤC MỚI =====
        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(DanhMucXe danhMuc)
        {
            if (ModelState.IsValid)
            {
                // Kiểm tra nếu IdDanhMuc đã tồn tại trong cơ sở dữ liệu
                var existingDanhMuc = db.DanhMucXes.FirstOrDefault(d => d.IdDanhMuc == danhMuc.IdDanhMuc);
                if (existingDanhMuc != null)
                {
                    ModelState.AddModelError("IdDanhMuc", "Mã danh mục đã tồn tại. Vui lòng nhập mã khác.");
                    return View(danhMuc); // Trả về view và hiển thị lỗi
                }

                db.DanhMucXes.Add(danhMuc); // Thêm danh mục mới vào cơ sở dữ liệu
                db.SaveChanges(); // Lưu vào cơ sở dữ liệu
                TempData["Success"] = "Thêm danh mục thành công!";
                return RedirectToAction("Index");
            }
            return View(danhMuc);
        }


        // ===== CHỈNH SỬA DANH MỤC =====
        public ActionResult Edit(string id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var danhMuc = db.DanhMucXes.Find(id);
            if (danhMuc == null)
                return HttpNotFound();

            return View(danhMuc);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(DanhMucXe danhMuc)
        {
            if (ModelState.IsValid)
            {
                var dm = db.DanhMucXes.Find(danhMuc.IdDanhMuc);
                if (dm != null)
                {
                    dm.TenDanhMuc = danhMuc.TenDanhMuc;
                    dm.MoTa = danhMuc.MoTa;
                    db.SaveChanges();
                    TempData["Success"] = "Cập nhật danh mục thành công!";
                    return RedirectToAction("Index");
                }
            }
            return View(danhMuc);
        }

        // ===== XÓA DANH MỤC =====

        // GET: Xác nhận xóa
        public ActionResult Delete(string id)
        {
            if (string.IsNullOrEmpty(id))
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var danhMuc = db.DanhMucXes.Find(id);
            if (danhMuc == null)
                return HttpNotFound();

            return View(danhMuc);  // Trả về trang xác nhận xóa
        }

        // POST: Xác nhận xóa
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(string id)
        {
            if (string.IsNullOrEmpty(id))
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var danhMuc = db.DanhMucXes.Find(id);
            if (danhMuc == null)
                return HttpNotFound();

            db.DanhMucXes.Remove(danhMuc);
            db.SaveChanges();

            TempData["Success"] = "Xóa danh mục thành công!";
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                db.Dispose();
            base.Dispose(disposing);

        }
    }
}