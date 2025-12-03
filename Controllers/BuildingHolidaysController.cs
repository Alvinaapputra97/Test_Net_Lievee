using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using System.Net;
using System.Web;
using System.Web.Mvc;
using Test_Net_Lievee.Models;

namespace Test_Net_Lievee.Controllers
{
    public class BuildingHolidaysController : Controller
    {
        private TestNet_LieveeEntities1 db = new TestNet_LieveeEntities1();

        // GET: BuildingHolidays
        public async Task<ActionResult> Index()
        {
            return View(await db.BuildingHolidays.ToListAsync());
        }

        // GET: BuildingHolidays/Details/5
        public async Task<ActionResult> Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            BuildingHoliday buildingHoliday = await db.BuildingHolidays.FindAsync(id);
            if (buildingHoliday == null)
            {
                return HttpNotFound();
            }
            return View(buildingHoliday);
        }

        // GET: BuildingHolidays/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: BuildingHolidays/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create([Bind(Include = "HolidayID,HolidayDate,HolidayName,Description,HolidayType,IsOperational,CreatedBy,CreatedAt")] BuildingHoliday buildingHoliday)
        {
            if (ModelState.IsValid)
            {
                db.BuildingHolidays.Add(buildingHoliday);
                await db.SaveChangesAsync();
                return RedirectToAction("Index");
            }

            return View(buildingHoliday);
        }

        // GET: BuildingHolidays/Edit/5
        public async Task<ActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            BuildingHoliday buildingHoliday = await db.BuildingHolidays.FindAsync(id);
            if (buildingHoliday == null)
            {
                return HttpNotFound();
            }
            return View(buildingHoliday);
        }

        // POST: BuildingHolidays/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit([Bind(Include = "HolidayID,HolidayDate,HolidayName,Description,HolidayType,IsOperational,CreatedBy,CreatedAt")] BuildingHoliday buildingHoliday)
        {
            if (ModelState.IsValid)
            {
                db.Entry(buildingHoliday).State = EntityState.Modified;
                await db.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            return View(buildingHoliday);
        }

        // GET: BuildingHolidays/Delete/5
        public async Task<ActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            BuildingHoliday buildingHoliday = await db.BuildingHolidays.FindAsync(id);
            if (buildingHoliday == null)
            {
                return HttpNotFound();
            }
            return View(buildingHoliday);
        }

        // POST: BuildingHolidays/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteConfirmed(int id)
        {
            BuildingHoliday buildingHoliday = await db.BuildingHolidays.FindAsync(id);
            db.BuildingHolidays.Remove(buildingHoliday);
            await db.SaveChangesAsync();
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
