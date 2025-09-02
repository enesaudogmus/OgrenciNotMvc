using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using OgrenciNotMvc.Models.EntityFramework;

namespace OgrenciNotMvc.Controllers
{
    public class KulüplerController : Controller
    {
        DbMvcOkulEntities db = new DbMvcOkulEntities();

        // GET: Kulüpler
        public ActionResult Index()
        {

            var kulüpler = db.TBLKULUPLER.ToList();
            return View(kulüpler);
        }
        [HttpGet]
        public ActionResult YeniKulüp()
        {
            return View();
        }
        [HttpPost]
        public ActionResult YeniKulüp(TBLKULUPLER p2)
        {
            db.TBLKULUPLER.Add(p2);
            db.SaveChanges();
            return View();
        }
       
        public ActionResult Sil(int id)
        {
            var kulüp =  db.TBLKULUPLER.Find(id);
            db.TBLKULUPLER.Remove(kulüp);
            db.SaveChanges();
            return RedirectToAction("Index");

            
        }
        public ActionResult KulüpGetir(int id)
        {
            var Kulüp2 = db.TBLKULUPLER.Find(id);
            return View("KulüpGetir",Kulüp2);
        }
        public ActionResult Guncelle(TBLKULUPLER p)
        {
            var klp = db.TBLKULUPLER.Find(p.KULUPID);
            klp.KULUPAD = p.KULUPAD;
            db.SaveChanges();
            return RedirectToAction("Index", "Kulüpler");
        }
        
    }
}