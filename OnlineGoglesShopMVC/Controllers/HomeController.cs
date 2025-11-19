using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data;
using System.Data.Entity;
using OnlineGoglesShopMVC.Models;
using System.Web.Services.Description;

namespace OnlineGoglesShopMVC.Controllers
{
    public class HomeController : Controller
    {
        // GET: Home
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult About()
        {
            return View();
        }

        public ActionResult Shop()
        {
            return View();
        }

        public ActionResult Contact()
        {
            return View();
        }

        public ActionResult Registration()
        {
            return View();
        }

        public ActionResult Login()
        {
            return
                View();
        }
        [HttpPost]
        public ActionResult Registration(TblUser tblUser)
        {
            using(GogglesShopEntities db=new GogglesShopEntities())
            {
                if(ModelState.IsValid)
                {
                    db.TblUsers.Add(tblUser);
                    db.SaveChanges();
                    Response.Write("<script>alert('Registration Sucess')</script>");
                   // ViewBag.message = "Success";
                    ModelState.Clear();
                }
            }
            return View();
        }
        [HttpPost]
        public ActionResult Login(TblUser tblUser)
        {
            using (GogglesShopEntities db = new GogglesShopEntities())
            {
                if (ModelState.IsValid)
                {
                    var obj = db.TblUsers.Where(r => r.userName.Equals(r.userName) && r.password.Equals(r.password)).FirstOrDefault();
                    if(obj!=null)
                    {
                        return RedirectToAction("Shop");
                    }
                    ModelState.Clear();
                }
            }

            return
                View();
        }
    }
}