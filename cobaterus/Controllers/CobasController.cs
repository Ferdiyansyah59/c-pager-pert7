using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Http;
using cobaterus.Models;

namespace cobaterus.Controllers
{
    public class CobasController : ApiController
    {
        private cobaterusContext db = new cobaterusContext();

        // GET api/Cobas
        public IEnumerable<Coba> GetCobas()
        {
            return db.Cobas.AsEnumerable();
        }

        // GET api/Cobas/5
        public Coba GetCoba(int id)
        {
            Coba coba = db.Cobas.Find(id);
            if (coba == null)
            {
                throw new HttpResponseException(Request.CreateResponse(HttpStatusCode.NotFound));
            }

            return coba;
        }

        // PUT api/Cobas/5
        public HttpResponseMessage PutCoba(int id, Coba coba)
        {
            if (ModelState.IsValid && id == coba.id)
            {
                db.Entry(coba).State = EntityState.Modified;

                try
                {
                    db.SaveChanges();
                }
                catch (DbUpdateConcurrencyException)
                {
                    return Request.CreateResponse(HttpStatusCode.NotFound);
                }

                return Request.CreateResponse(HttpStatusCode.OK);
            }
            else
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest);
            }
        }

        // POST api/Cobas
        public HttpResponseMessage PostCoba(Coba coba)
        {
            if (ModelState.IsValid)
            {
                db.Cobas.Add(coba);
                db.SaveChanges();

                HttpResponseMessage response = Request.CreateResponse(HttpStatusCode.Created, coba);
                response.Headers.Location = new Uri(Url.Link("DefaultApi", new { id = coba.id }));
                return response;
            }
            else
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest);
            }
        }

        // DELETE api/Cobas/5
        public HttpResponseMessage DeleteCoba(int id)
        {
            Coba coba = db.Cobas.Find(id);
            if (coba == null)
            {
                return Request.CreateResponse(HttpStatusCode.NotFound);
            }

            db.Cobas.Remove(coba);

            try
            {
                db.SaveChanges();
            }
            catch (DbUpdateConcurrencyException)
            {
                return Request.CreateResponse(HttpStatusCode.NotFound);
            }

            return Request.CreateResponse(HttpStatusCode.OK, coba);
        }

        protected override void Dispose(bool disposing)
        {
            db.Dispose();
            base.Dispose(disposing);
        }
    }
}