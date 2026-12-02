using Microsoft.AspNetCore.Mvc;
//using PowerGym.Presentation.Models;
using System.Diagnostics;

namespace PowerGym.Presentation.Controllers;
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }


        
    }

