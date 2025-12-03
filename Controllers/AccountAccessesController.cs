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
using System.Security.Cryptography;
using System.Text;
using System.Configuration;
using System.Data.SqlClient;

namespace Test_Net_Lievee.Controllers
{
    public class AccountAccessesController : Controller
    {
        private TestNet_LieveeEntities1 db = new TestNet_LieveeEntities1();

        // GET: AccountAccesses
        public async Task<ActionResult> Index()
        {
            return View(await db.AccountAccesses.ToListAsync());
        }

        // GET: AccountAccesses/Details/5
        public async Task<ActionResult> Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            AccountAccess accountAccess = await db.AccountAccesses.FindAsync(id);
            if (accountAccess == null)
            {
                return HttpNotFound();
            }
            return View(accountAccess);
        }

        // GET: AccountAccesses/Create
        public ActionResult Create()
        {
            return View();
        }


        // POST: AccountAccesses/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        public ActionResult Create(AccountAccess acc)
        {
            if (db.AccountAccesses.Any(x => x.FullName == acc.FullName & x.Email == acc.Email))
            {
                ViewBag.Message = "Email or FullName Already Exist ";
                Response.Write("<script>alert('Email or FullName Already Exist ')</script>");
            }
            else
            {
                Function fu = new Function();
                
                String SqlCon = ConfigurationManager.ConnectionStrings["ConnDB"].ConnectionString;
                using (SqlConnection con = new SqlConnection(SqlCon))
                {
                    string SqlInsert = @"INSERT INTO AccountAccess (FullName,Email,Password,Level,CreateBy,CreatedAt)
                                    VALUES(@FullName, @Email, @Password, @Level, @CreateBy, @CreatedAt)";
                    using (SqlCommand cmd = new SqlCommand(SqlInsert, con))
                    {
                        //cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@FullName", acc.FullName);
                        cmd.Parameters.AddWithValue("@Email", acc.Email);
                        cmd.Parameters.AddWithValue("@Password", fu.encryption(acc.Password));
                        cmd.Parameters.AddWithValue("@Level", acc.Level);
                        cmd.Parameters.AddWithValue("@CreateBy", Session["FullName"]);
                        cmd.Parameters.AddWithValue("@CreatedAt", DateTime.Now);
                        //cmd.Parameters.AddWithValue("@status", "INSERT");
                        con.Open();
                        ViewData["result"] = cmd.ExecuteNonQuery();
                        con.Close();
                    }
                }
                Response.Write("<script>alert('Input Data Account Successfull')</script>");
                return RedirectToAction("Index", "AccountAccesses");
            }
            return View();
        } 
       

        // GET: AccountAccesses/Edit/5
        public async Task<ActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            AccountAccess accountAccess = await db.AccountAccesses.FindAsync(id);
            if (accountAccess == null)
            {
                return HttpNotFound();
            }
            return View(accountAccess);
        }

        // POST: AccountAccesses/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit([Bind(Include = "AccId,FullName,Email,Password,Level,CreateBy,CreatedAt")] AccountAccess accountAccess)
        {

            string testpass = accountAccess.Password;

            Function fu = new Function();

            String SqlCon = ConfigurationManager.ConnectionStrings["ConnDB"].ConnectionString;
            using (SqlConnection con = new SqlConnection(SqlCon))
            {
                string SqlInsert = @"Update AccountAccess set FullName=@FullName,
                                                              Email=@Email,
                                                              Password=@Password,
                                                              Level=@Level where AccId =@AccId";
                using (SqlCommand cmd = new SqlCommand(SqlInsert, con))
                {
                    //cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@FullName", accountAccess.FullName);
                    cmd.Parameters.AddWithValue("@Email", accountAccess.Email);
                    cmd.Parameters.AddWithValue("@Password", fu.encryption(accountAccess.Password));
                    cmd.Parameters.AddWithValue("@Level", accountAccess.Level);
                    cmd.Parameters.AddWithValue("@AccId", accountAccess.AccId);
                  
                    //cmd.Parameters.AddWithValue("@status", "INSERT");
                    con.Open();
                    Object result = cmd.ExecuteNonQuery();
                    con.Close();
                }
            }
            Response.Write("<script>alert('Input Data Account Successfull')</script>");
            return RedirectToAction("Index", "AccountAccesses");

            //if (ModelState.IsValid)
            //{
            //    db.Entry(accountAccess).State = EntityState.Modified;
            //    await db.SaveChangesAsync();
            //    return RedirectToAction("Index");
            //}
            //return View(accountAccess);


        }

        // GET: AccountAccesses/Delete/5
        public async Task<ActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            AccountAccess accountAccess = await db.AccountAccesses.FindAsync(id);
            if (accountAccess == null)
            {
                return HttpNotFound();
            }
            return View(accountAccess);
        }

        // POST: AccountAccesses/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteConfirmed(int id)
        {
            AccountAccess accountAccess = await db.AccountAccesses.FindAsync(id);
            db.AccountAccesses.Remove(accountAccess);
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
