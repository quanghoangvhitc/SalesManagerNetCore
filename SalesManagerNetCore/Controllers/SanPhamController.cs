using Microsoft.AspNetCore.Mvc;
using SalesManagerNetCore.Models;
using SalesManagerNetCore.Models.DanhMuc;
using SalesManagerNetCore.ViewModels.DanhMuc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SalesManagerNetCore.Controllers
{
    public class SanPhamController : Controller
    {
        public int ItemInPage { get; }

        private readonly SanPham model;
        public SanPhamController()
        {
            ItemInPage = Models.DbInfo.ItemPage;
            model = new SanPham();
        }
        private int getPageSize(int index, int t)
        {
            int limit = index + 4;
            if (t < limit)
                limit = t;

            return limit;
        }
        private int getPageStart(int p, int t)
        {
            int index = 1;
            if (p > 2 && p < t && t >= 5)
            {
                index = p - 2;
                if (t <= index + 4)
                    index = t-4;
            }
            if (p == t && t > 4)
            {
                index = p - 4;
            }
            return index;
        }
        [HttpGet]
        public IActionResult Index(int p = 1, string mamh = "")
        {
            List<VSanPham> lstValue = null;
            if (string.IsNullOrEmpty(mamh))
                lstValue = model.GetAllSanPham();
            else
            {
                if (!mamh.Equals("CHECKEARRINGS"))
                    lstValue = model.GetAllSanPham(mamh);
            }
            if (!string.IsNullOrEmpty(mamh) && mamh.Equals("CHECKEARRINGS"))
            {
                ViewBag.LayoutPath = "_EarringsLayout";

                List<VEarring> earrings = model.SearchSanPhamEarring();

                return View("CheckEarring", earrings);
            }
            int totalPage = (lstValue.Count % ItemInPage) == 0 ? (lstValue.Count / ItemInPage) : (lstValue.Count / ItemInPage) + 1;
            int pageStart = getPageStart(p, totalPage);

            ViewBag.mamh = mamh;
            ViewBag.Page = p;
            ViewBag.PageStart = pageStart;
            ViewBag.Limit = getPageSize(pageStart, totalPage);
            ViewBag.TotalPage = totalPage;

            return View(lstValue.Take(ItemInPage * p).Skip((p - 1) * ItemInPage));
        }
        [HttpGet("Search")]
        public IActionResult Search(int p = 1, string f = "")
        {
            string searchValue = f;
            //object SearchSpValue = HttpContext.Request.Form["SearchSpValue"];
            //if (SearchSpValue != null)
            //    searchValue = SearchSpValue.ToString().Trim();
            if (string.IsNullOrEmpty(searchValue))
                return Redirect("/");

            List<VSanPham> lstValue = model.SearchSanPham(searchValue);

            ViewBag.ctrl = "Search";
            ViewBag.searchValue = searchValue;
            ViewBag.Page = p;
            ViewBag.TotalPage = (lstValue.Count % ItemInPage) == 0 ? (lstValue.Count / ItemInPage) : (lstValue.Count / ItemInPage) + 1;

            return View("Index", lstValue.Take(ItemInPage * p).Skip((p - 1) * ItemInPage));
        }
        [HttpGet("SearchEarring")]
        public IActionResult SearchSanPhamEarring(string f = "")
        {
            string searchValue = f;
            //object SearchSpValue = HttpContext.Request.Form["SearchSpValue"];
            //if (SearchSpValue != null)
            //    searchValue = SearchSpValue.ToString().Trim();
            if (string.IsNullOrEmpty(searchValue))
                return Redirect("/");

            List<VEarring> lstValue = model.SearchSanPhamEarring(searchValue);

            ViewBag.LayoutPath = "_EarringsLayout";
            ViewBag.searchValue = searchValue;

            return View("CheckEarring", lstValue);
        }
        [HttpGet("sanpham/{masp}")]
        public IActionResult GetCtSanPham(string masp)
        {
            VSanPhamCt valueCt = model.GetCtSanPham(masp);
            return View("CtSanPham", valueCt);
        }
    }
}
