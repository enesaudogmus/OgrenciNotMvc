using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using OgrenciNotMvc.Models.EntityFramework;

namespace OgrenciNotMvc.Controllers
{

    public class OgrenciController : Controller
    {
        DbMvcOkulEntities db = new DbMvcOkulEntities();
        // GET: Ogrenci
        public ActionResult Index()
        {

            var ogrenciler = db.TBLOGRENCİLER.ToList();
            return View(ogrenciler);
        }

        [HttpGet]
        public ActionResult Yeniogrenci()
        {
            List<SelectListItem> degerler = (from i in db.TBLKULUPLER.ToList()

                                             select new SelectListItem
                                             {
                                                 Text = i.KULUPAD,
                                                 Value = i.KULUPAD.ToString()
                                             }).ToList();


            ViewBag.dgr = degerler;
                                           
            return View();
        }
        [HttpPost]
        public ActionResult YeniOgrenci(TBLOGRENCİLER p3)
        {
            var klp = db.TBLKULUPLER.Where(m => m.KULUPID == p3.TBLKULUPLER.KULUPID).FirstOrDefault();
            p3.TBLKULUPLER = klp;   
            db.TBLOGRENCİLER.Add(p3);
            db.SaveChanges();
            return RedirectToAction("Index");

        }
        public ActionResult Sil(int id)
        {
            var ogrenci = db.TBLOGRENCİLER.Find(id);
            db.TBLOGRENCİLER.Remove(ogrenci);
            db.SaveChanges();
            return RedirectToAction("Index");
        }
        public ActionResult OgrenciGetir(int id)
        {
            var ogrenci = db.TBLOGRENCİLER.Find(id);

            List<SelectListItem> degerler = (from i in db.TBLKULUPLER.ToList()

                                             select new SelectListItem
                                             {
                                                 Text = i.KULUPAD,
                                                 Value = i.KULUPAD.ToString()
                                             }).ToList();


            ViewBag.dgr = degerler;




            return View("OgrenciGetir", ogrenci);
        }
        public ActionResult Güncelle(TBLOGRENCİLER p)
        {
            var ogr = db.TBLOGRENCİLER.Find(p.OGRENCIID);
            ogr.OGRAD = p.OGRAD;
            ogr.OGRSOYAD = p.OGRSOYAD;
            ogr.OGRFOTOGRAF = p.OGRFOTOGRAF;
            ogr.TBLKULUPLER = p.TBLKULUPLER;
            ogr.OGRCINSIYET = p.OGRCINSIYET;
            db.SaveChanges();
            return RedirectToAction("Index", "Ogrenci");


            
        }
    }
}
