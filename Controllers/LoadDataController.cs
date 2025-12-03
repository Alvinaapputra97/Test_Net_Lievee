using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using Test_Net_Lievee.Models;

namespace Test_Net_Lievee.Controllers
{
    public class LoadDataController : Controller
    {
        private TestNet_LieveeEntities1 db = new TestNet_LieveeEntities1();
        // GET: LoadData
        public ActionResult Index(DateTime? DateFrom, DateTime? DateTo)
        {
            if (Session["UserEmail"] != null)
            {
                var model = new FilterData();

                // Populate input fields back to UI
                model.DateFrom = DateFrom;
                model.DateTo = DateTo;

                // Base query
                var query = db.Visitors.AsQueryable();

                // Apply filters
                if (DateFrom.HasValue)
                {
                    query = query.Where(x => x.CreatedAt >= DateFrom.Value);
                }

                if (DateTo.HasValue)
                {
                    // Add 1 day to include full range until 23:59:59
                    DateTime toDate = DateTo.Value.AddDays(1);
                    query = query.Where(x => x.CreatedAt < toDate);
                }

                model.ResultList = query
                    .OrderByDescending(x => x.CreatedAt)
                    .ToList();

                return View(model);
            }
            else
            {
                return RedirectToAction("Login", "Account");
            }

        }

        // GET: Visitors/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Visitor visitor = db.Visitors.Find(id);
            if (visitor == null)
            {
                return HttpNotFound();
            }
            return View(visitor);
        }

        // GET: Visitors/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Visitors/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "VisitorID,FullName,IDNumber,PhoneNumber,Company,ApprovalStatus,CreateBy,CreatedAt")] Visitor visitor)
        {
            if (ModelState.IsValid)
            {
                db.Visitors.Add(visitor);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(visitor);
        }

        // GET: Visitors/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Visitor visitor = db.Visitors.Find(id);
            if (visitor == null)
            {
                return HttpNotFound();
            }
            return View(visitor);
        }

        // POST: Visitors/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "VisitorID,FullName,IDNumber,PhoneNumber,Company,ApprovalStatus,CreateBy,CreatedAt")] Visitor visitor)
        {
            if (ModelState.IsValid)
            {
                db.Entry(visitor).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(visitor);
        }

        // GET: Visitors/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Visitor visitor = db.Visitors.Find(id);
            if (visitor == null)
            {
                return HttpNotFound();
            }
            return View(visitor);
        }

        // POST: Visitors/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Visitor visitor = db.Visitors.Find(id);
            db.Visitors.Remove(visitor);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}