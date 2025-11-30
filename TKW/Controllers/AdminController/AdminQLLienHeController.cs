using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using TKW.Models;

namespace TKW.Controllers
{
    public class AdminQLLienHeController : Controller
    {
        // GET: AdminQLLienHe
        WebsiteMuaBanOtoDBEntities db = new WebsiteMuaBanOtoDBEntities();
        // Hiển thị danh sách liên hệ
        public ActionResult Index()
        {
            // Lấy danh sách các liên hệ từ cơ sở dữ liệu
            var lienHes = db.LienHes
                            .Include("Xe") // Include thông tin xe nếu cần
                            .OrderByDescending(lh => lh.NgayGui)
                            .ToList();

            // Truyền danh sách liên hệ vào View
            return View(lienHes);
        }

        // Chi tiết liên hệ
        public ActionResult Details(int id)
        {
            var lienHe = db.LienHes
                           .Include("Xe")
                           .FirstOrDefault(lh => lh.IdLienHe == id);

            if (lienHe == null)
            {
                return HttpNotFound();
            }

            return View(lienHe);
        }

        // Xóa liên hệ
        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(int id)
        {
            var lienHe = db.LienHes.Find(id);

            if (lienHe != null)
            {
                db.LienHes.Remove(lienHe);
                db.SaveChanges();
            }

            return RedirectToAction("Index");
        }
    }
}