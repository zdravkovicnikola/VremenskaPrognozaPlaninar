using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using VremenskaPrognozaPlaninar.Models;

namespace VremenskaPrognozaPlaninar.Controllers
{
    public class HomeController : Controller
    {
        private List<GradModel> gradovi = new List<GradModel>
    {
        new GradModel { Ime = "beograd", Opis = "Beograd je poznat po Kalemegdanskoj tvrđavi, Skadarliji i bogatoj istoriji." },
        new GradModel { Ime = "novi-sad", Opis = "Novi Sad je grad kulture, domaćin EXIT festivala i prelepe tvrđave." },
        new GradModel { Ime = "nis", Opis = "Niš je rodni grad cara Konstantina, poznat po Ćele kuli i vrhunskom roštilju." }
    };
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }
        public ActionResult Grad(string ime) //novi-sad
        {
            var model = gradovi.FirstOrDefault(g => g.Ime == ime.ToLower());


            return View(model);
        }
    }
}