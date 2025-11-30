using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using TKW.Models;

namespace TKW.Controllers
{
    public class AdminQLDoanhThuController : Controller
    {
        // GET: AdminQLDoanhThu
        WebsiteMuaBanOtoDBEntities db = new WebsiteMuaBanOtoDBEntities();
        // Trang chủ Admin - Tổng Doanh Thu
        public ActionResult Index()
        {
            // Tính tổng doanh thu (từ tất cả các xe đã bán)
            var tongDoanhThu = db.Xes
                .Where(x => x.TrangThaiTin == "Đã bán")
                .Sum(x => (decimal?)x.Gia) ?? 0;

            // Tính tổng doanh thu theo quý
            var doanhThuTheoQuy = GetDoanhThuTheoQuy();

            // Tính tổng doanh thu theo năm
            var doanhThuTheoNam = GetDoanhThuTheoNam();

            var model = new DashboardViewModel
            {
                TongDoanhThu = tongDoanhThu,
                DoanhThuTheoQuy = doanhThuTheoQuy,
                DoanhThuTheoNam = doanhThuTheoNam
            };

            return View(model);
        }

        // Lấy doanh thu theo quý
        private List<DoanhThuTheoQuy> GetDoanhThuTheoQuy()
        {
            return db.Xes
                .Where(x => x.TrangThaiTin == "Đã bán")
                .GroupBy(x => new {
                    Year = x.NgayDang.HasValue ? x.NgayDang.Value.Year : 0,
                    Quy = x.NgayDang.HasValue ? (x.NgayDang.Value.Month - 1) / 3 + 1 : 0
                })
                .Select(g => new DoanhThuTheoQuy
                {
                    Nam = g.Key.Year,
                    Quy = g.Key.Quy,
                    DoanhThu = g.Sum(x => (decimal?)x.Gia) ?? 0
                })
                .OrderBy(g => g.Nam)
                .ThenBy(g => g.Quy)
                .ToList();
        }
        // Lấy doanh thu theo năm
        private List<DoanhThuTheoNam> GetDoanhThuTheoNam()
        {
            return db.Xes
                .Where(x => x.TrangThaiTin == "Đã bán")
                .GroupBy(x => x.NgayDang.HasValue ? x.NgayDang.Value.Year : 0)
                .Select(g => new DoanhThuTheoNam
                {
                    Nam = g.Key,
                    DoanhThu = g.Sum(x => (decimal?)x.Gia) ?? 0
                })
                .OrderBy(g => g.Nam)
                .ToList();
        }
    }
}