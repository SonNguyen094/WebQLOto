using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using TKW.Models;

namespace TKW.Controllers
{
    public class AdminNguoiDungController : Controller
    {
        // GET: AdminNguoiDung
        private WebsiteMuaBanOtoDBEntities db = new WebsiteMuaBanOtoDBEntities();

        // ===== Danh sách người dùng =====
        public ActionResult Index()
        {
            var nguoiDungs = db.NguoiDungs.OrderBy(u => u.HoTen).ToList();
            return View(nguoiDungs);
        }

        // ===== Thêm người dùng =====
        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(NguoiDung model)
        {
            if (ModelState.IsValid)
            {
                db.NguoiDungs.Add(model);
                db.SaveChanges();
                TempData["Success"] = "Thêm người dùng thành công!";
                return RedirectToAction("Index");
            }
            return View(model);
        }

        // ===== Chỉnh sửa người dùng =====
        public ActionResult Edit(int id)
        {
            var nguoiDung = db.NguoiDungs.Find(id);
            if (nguoiDung == null) return HttpNotFound();
            return View(nguoiDung);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(NguoiDung model)
        {
            if (ModelState.IsValid)
            {
                var nguoiDung = db.NguoiDungs.Find(model.IdNguoiDung);
                if (nguoiDung == null) return HttpNotFound();

                nguoiDung.HoTen = model.HoTen;
                nguoiDung.Email = model.Email;
                nguoiDung.DienThoai = model.DienThoai;
                nguoiDung.VaiTro = model.VaiTro; // Admin / Seller / User
                db.SaveChanges();

                TempData["Success"] = "Cập nhật người dùng thành công!";
                return RedirectToAction("Index");
            }
            return View(model);
        }

        // ===== Xóa người dùng =====
        public ActionResult Delete(int id)
        {
            var nguoiDung = db.NguoiDungs.Find(id);
            if (nguoiDung == null) return HttpNotFound();
            return View(nguoiDung);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var nguoiDung = db.NguoiDungs.Find(id);
            if (nguoiDung != null)
            {
                db.NguoiDungs.Remove(nguoiDung);
                db.SaveChanges();
                TempData["Success"] = "Xóa người dùng thành công!";
            }
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}