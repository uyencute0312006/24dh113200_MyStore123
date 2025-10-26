using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace _24dh113200_MyStore.Areas.Admin.Controllers
{
    public class HomeAdminController : Controller
    {
        // GET: Admin/HomeAdmin
       
            public ActionResult Index()
        {
            ViewBag.ShowWelcomeImage = true; // hiện hình
            return View();
        }
    }
        
    }
