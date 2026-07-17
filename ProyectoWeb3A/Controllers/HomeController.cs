using ProyectoWeb3A.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Helpers;
using System.Web.Mvc;

namespace ProyectoWeb3A.Controllers
{
    public class HomeController : Controller
    {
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
        public ActionResult LogIn()
        {
            ViewBag.Message = "inicia sesión para continuar";
            ViewBag.Count = 10;

            return View();
        }
        [HttpPost]
        public ActionResult LogIn(User user)
        {
            List<User> users = new List<User>();

            db_model db = new db_model();

            users = db.Users.ToList();
            
            if (users.Any(x => x.Email == user.Email && x.Password == user.Password))
            {
                user = users.FirstOrDefault(x => x.Email == user.Email && x.Password == user.Password);
                Session["Id"] = user.Id_User;
                Session["Email"] = user.Email;
                Session["Bowie"] = "Tu texto a elegir";
                return RedirectToAction("Index", "Home");
            }
            else
            {
                ViewBag.Reponse = "Error en correo o contraseña.";
                return View(user);  
            }
        }
        public ActionResult Register()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Register(User user)
        {
            db_model db = new db_model();

            if (ModelState.IsValid)
            {
                db.Users.Add(user);

                db.SaveChanges();
    
                return RedirectToAction("LogIn", "Home");
            }
            else
            {
                return View(user);
            }

        }
        public ActionResult LogOut()
        {
            //Session["Id"] = 0;
            Session.Abandon();
            return RedirectToAction("LogIn", "Home");
        }
        public ActionResult ListUsers()
        {
            db_model db = new db_model();

            return View(db.Users.ToList());
        }
        public ActionResult Delete(int Id_User)
        {
            db_model db = new db_model();
            User user = new User();
            user = db.Users.Find(Id_User);
            db.Users.Remove(user);
            db.SaveChanges();

            return RedirectToAction("ListUsers", "Home");
        }
        public ActionResult Details(int Id_User)
        {
            db_model db = new db_model();
            User user = db.Users.Find(Id_User);

            return View(user);
        }
        public ActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Create(User user)
        {
            db_model db = new db_model();

            if (ModelState.IsValid)
            {
                db.Users.Add(user);

                db.SaveChanges();

                return RedirectToAction("ListUsers", "Home");
            }
            else
            {
                return View(user);
            }

        }
        public ActionResult Edit(int Id_User)
        {
            db_model db = new db_model();
            User user = db.Users.Find(Id_User);

            return View(user);
        }
        [HttpPost]
        public ActionResult Edit(User user)
        {
            db_model db = new db_model();
            if (ModelState.IsValid) 
            {
                db.Entry(user).State = EntityState.Modified;
                db.SaveChanges();

                return RedirectToAction("ListUsers", "Home");
            }
            else
            {
                return View(user);
            }
        }
    }
}