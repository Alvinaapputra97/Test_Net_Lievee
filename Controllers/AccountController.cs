using Test_Net_Lievee.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Web.Security;

namespace Test_Net_Lievee.Controllers
{
    public class AccountController : Controller
    {
        TestNet_LieveeEntities1 db = new TestNet_LieveeEntities1();
        // GET: Account
        
        public ActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public ActionResult Register()
        {

            var Holidays = db.BuildingHolidays.ToList();

            // Loop data (misalnya untuk log, debug, dsb.)
            foreach (var v in Holidays)
            {
                if(v.HolidayDate.ToString("yyyy-MM-dd") == DateTime.Now.ToString("yyyy-MM-dd"))
                {
                   
                    return RedirectToAction("RegisterDisable", "Account");
                }
                
            }
            return View();
        }

        [HttpPost]
        public ActionResult Register(Visitor visit)
        {
                    

            if (db.Visitors.Any(x => x.IDNumber == visit.IDNumber & x.FullName ==visit.FullName) )
            {
                ViewBag.Message = "ID Number or FullName Already Exist ";
                Response.Write("<script>alert('ID Number or FullName Already Exist ')</script>");
            }
            else
            {
                String SqlCon = ConfigurationManager.ConnectionStrings["ConnDB"].ConnectionString;
                using (SqlConnection con = new SqlConnection(SqlCon))
                {
                    string SqlInsert = @"INSERT INTO Visitors (FullName,IDNumber,PhoneNumber,Company,ApprovalStatus,CreateBy,CreatedAt)
                                    VALUES(@FullName, @IDNumber, @PhoneNumber, @Company, @ApprovalStatus, @CreateBy, @CreatedAt)";
                    using (SqlCommand cmd = new SqlCommand(SqlInsert, con))
                    {
                        //cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@FullName", visit.FullName);
                        cmd.Parameters.AddWithValue("@IDNumber", visit.IDNumber);
                        cmd.Parameters.AddWithValue("@PhoneNumber", visit.PhoneNumber);
                        cmd.Parameters.AddWithValue("@Company", visit.Company);
                        cmd.Parameters.AddWithValue("@ApprovalStatus", "Approve");
                        cmd.Parameters.AddWithValue("@CreateBy", "System");
                        cmd.Parameters.AddWithValue("@CreatedAt", DateTime.Now);
                        //cmd.Parameters.AddWithValue("@status", "INSERT");
                        con.Open();
                        ViewData["result"] = cmd.ExecuteNonQuery();
                        con.Close();
                    }
                }
                Response.Write("<script>alert('Registration Successfull')</script>");
                return RedirectToAction("SuccessRegister");
            }
            return View();
        }


        public ActionResult SuccessRegister()
        {
            return View();
        }
        [HttpGet]
        public ActionResult Login()
        {
            if (Session["UserEmail"] != null)
            {
                return RedirectToAction("Index", "Home");
            }
            else
            {
                return View();
            }

        }

        [HttpPost]
        public ActionResult Login(AccountAccess My)
        {

            if (My.Email == null || My.Password == null)
            {
                Response.Write("<script>alert('Make Sure Username and Password must be fill')</script>");
            }
            else
            {
                Function Fu = new Function();
                string passMd5 = Fu.encryption(My.Password);

                var query = db.AccountAccesses.SingleOrDefault(m => m.Email == My.Email && m.Password == passMd5);
                
                if (query != null)
                {

                    Session["UserEmail"] = My.Email;

                    Session["FullName"] = GetValueLogin(My.Email);



                    Response.Write("<script>alert('Login Successfull')</script>");

                    return RedirectToAction("Index", "Home");
                }
                else
                {
                    Response.Write("<script>alert('Login Failed')</script>");
                }
            }

            return View();
        }

        public object GetValueLogin(string email)
        {
            DataSet ds = new DataSet();
            String SqlCon = ConfigurationManager.ConnectionStrings["ConnDB"].ConnectionString;
            using (SqlConnection con = new SqlConnection(SqlCon))
            {
                using (SqlCommand cmd = new SqlCommand("sp_GetDetails", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@Email", SqlDbType.VarChar, 30).Value = email;
                    con.Open();
                    SqlDataAdapter sda = new SqlDataAdapter(cmd);
                    sda.Fill(ds);
                    for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                    {
                        
                       return  ds.Tables[0].Rows[i]["FullName"].ToString();
                        
                    }
                   
                }
                con.Close();
            }
                throw new NotImplementedException();
        }

        public ActionResult LogOut()
        {
            Session.Abandon();
            Response.Write("<script>alert('Successfully LogOut')</script>");
            return RedirectToAction("Login", "Account");
            
        }

        public ActionResult RegisterDisable()
        {
            var Holidays = db.BuildingHolidays.ToList();
            string InfoLibur = "";
            // Loop data (misalnya untuk log, debug, dsb.)
            foreach (var v in Holidays)
            {
                if (v.HolidayDate.ToString("yyyy-MM-dd") == DateTime.Now.ToString("yyyy-MM-dd"))
                {
                    InfoLibur = v.HolidayName;
                    
                }

            }
            ViewBag.Message = "WE APOLOGIZE, DUE TO THE "+ InfoLibur +" HOLIDAY, THIS BUILDING IS CURRENTLY CLOSED. SERVICES ARE UNAVAILABLE AT THIS TIME. PLEASE PROCEED WITH YOUR REGISTRATION AT ANOTHER TIME.";
            //return RedirectToAction("RegisterDisable", "Account");
            return View();
        }
    }
}