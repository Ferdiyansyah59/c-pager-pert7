using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using cobaterus.Models;

namespace cobaterus.Controllers
{
    public class CobaController : Controller
    {
        private cobaterusContext db = new cobaterusContext();

        //
        // GET: /Coba/

        public ActionResult Index()
        {
            return View(db.Cobas.ToList());
        }

        //
        // GET: /Coba/Details/5

        public ActionResult Details(int id = 0)
        {
            Coba coba = db.Cobas.Find(id);
            if (coba == null)
            {
                return HttpNotFound();
            }
            return View(coba);
        }

        //
        // GET: /Coba/Create

        public ActionResult Create()
        {
            return View();
        }

        //
        // POST: /Coba/Create

        [HttpPost]
        public ActionResult Create(Coba coba)
        {
            if (ModelState.IsValid)
            {
                db.Cobas.Add(coba);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(coba);
        }

        //
        // GET: /Coba/Edit/5

        public ActionResult Edit(int id = 0)
        {
            Coba coba = db.Cobas.Find(id);
            if (coba == null)
            {
                return HttpNotFound();
            }
            return View(coba);
        }

        //
        // POST: /Coba/Edit/5

        [HttpPost]
        public ActionResult Edit(Coba coba)
        {
            if (ModelState.IsValid)
            {
                db.Entry(coba).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(coba);
        }

        //
        // GET: /Coba/Delete/5

        public ActionResult Delete(int id = 0)
        {
            Coba coba = db.Cobas.Find(id);
            if (coba == null)
            {
                return HttpNotFound();
            }
            return View(coba);
        }

        //
        // POST: /Coba/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(int id)
        {
            Coba coba = db.Cobas.Find(id);
            db.Cobas.Remove(coba);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            db.Dispose();
            base.Dispose(disposing);
        }
    }
}