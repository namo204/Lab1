using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace VoNgocPhuongNam.Controllers
{
    public class SachController : Controller
    {
        // GET: Sach
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult Sach()
        {
            ViewBag.Layout = "~/Views/Shared/_LayoutUser.cshtml";
            return View();
        }
        public ActionResult ChuDePartial()
        {
            return PartialView();
        }
        public ActionResult NXBPartial()
        {
            return PartialView();
        }
        public ActionResult NavPartial()
        {
            return PartialView();
        }
        public ActionResult SliderPartial()
        {
            return PartialView();
        }
        public ActionResult SachBanNhieuPartial()
        {
            return PartialView();
        }
        public ActionResult FooterPartial()
        {
            return PartialView();
        }
    }
}