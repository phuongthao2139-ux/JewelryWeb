using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using WebBanTS.Models;

namespace WebBanTS.Controllers
{
    // Khôi phục từ bin/WebBanTS.dll (file nguồn cũ bị ghi đè bằng nội dung file test)
    public class QuanLyController : Controller
    {
        QL_BanTrangSucEntities ql = new QL_BanTrangSucEntities();

        // GET: QuanLy
        public ActionResult Index()
        {
            return View(ql.tblNhanViens.ToList());
        }

        public ActionResult QLSP(string filterType, string keyword)
        {
            var sanPhams = ql.tblTrangSucs
                             .Where(p => p.Active == true)
                             .Include(p => p.tblLoaiTrangSuc)
                             .AsQueryable();

            if (!string.IsNullOrEmpty(keyword))
            {
                switch (filterType)
                {
                    case "ten":
                        sanPhams = sanPhams.Where(x => x.TenSP.Contains(keyword));
                        break;

                    case "loai":
                        sanPhams = sanPhams.Where(x => x.MaLoai.ToString() == keyword);
                        break;

                    default:
                        sanPhams = sanPhams.Where(x => x.TenSP.Contains(keyword) || x.SKU.Contains(keyword));
                        break;
                }
            }

            return View(sanPhams.OrderByDescending(x => x.MaSP).ToList());
        }

        [HttpGet]
        public ActionResult ThemSP()
        {
            var sp = new SanPham
            {
                ListLoais = ql.tblLoaiTrangSucs.ToList(),
                ListThuongHieus = ql.tblThuongHieux.ToList()
            };
            return View(sp);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ThemSP(SanPham sp)
        {
            ModelState.Remove("ListLoais");
            ModelState.Remove("ListThuongHieus");
            ModelState.Remove("ListHinhAnhs");
            ModelState.Remove("MaSP");

            if (ModelState.IsValid)
            {
                try
                {
                    var moi = new tblTrangSuc
                    {
                        SKU = !string.IsNullOrEmpty(sp.SKU) ? sp.SKU : "TS-" + DateTime.Now.Ticks.ToString().Substring(10),
                        TenSP = sp.TenSP,
                        GiaBIGINT = sp.GiaBIGINT,
                        MoTa = sp.MoTa,
                        MaLoai = sp.MaLoai,
                        MaThuongHieu = sp.MaThuongHieu,
                        MaChatLieu = sp.MaChatLieu,
                        MaBST = sp.MaBST,
                        SoLuong = sp.SoLuong ?? 0,
                        NgayTao = DateTime.Now,
                        Active = true
                    };

                    ql.tblTrangSucs.Add(moi);
                    ql.SaveChanges();
                    return RedirectToAction("QLSP");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Lỗi DB: " + ex.Message);
                }
            }

            sp.ListLoais = ql.tblLoaiTrangSucs.ToList();
            sp.ListThuongHieus = ql.tblThuongHieux.ToList();
            return View(sp);
        }

        [HttpGet]
        public ActionResult Edit(int id)
        {
            var sp = ql.tblTrangSucs.Find(id);
            if (sp == null)
            {
                return HttpNotFound();
            }

            var model = new SanPham
            {
                MaSP = sp.MaSP,
                SKU = sp.SKU,
                TenSP = sp.TenSP,
                MoTa = sp.MoTa,
                MaLoai = sp.MaLoai,
                GiaBIGINT = sp.GiaBIGINT,
                SoLuong = sp.SoLuong,
                Active = sp.Active,
                ListLoais = ql.tblLoaiTrangSucs.ToList(),
                ListThuongHieus = ql.tblThuongHieux.ToList()
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(SanPham model)
        {
            ModelState.Remove("ListLoais");
            ModelState.Remove("ListThuongHieus");

            if (ModelState.IsValid)
            {
                var sp = ql.tblTrangSucs.Find(model.MaSP);
                if (sp != null)
                {
                    sp.TenSP = model.TenSP;
                    sp.SKU = model.SKU;
                    sp.GiaBIGINT = model.GiaBIGINT;
                    sp.MaLoai = model.MaLoai;
                    sp.Active = model.Active;
                    ql.SaveChanges();
                    return RedirectToAction("QLSP");
                }
            }

            model.ListLoais = ql.tblLoaiTrangSucs.ToList();
            return View(model);
        }

        // Xóa mềm: chỉ ẩn sản phẩm
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var sp = ql.tblTrangSucs.Find(id);
            if (sp != null)
            {
                sp.Active = false;
                ql.SaveChanges();
            }
            return RedirectToAction("QLSP");
        }
    }
}
