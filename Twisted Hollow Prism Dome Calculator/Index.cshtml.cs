using Microsoft.AspNetCore.Mvc;
using System;

namespace TwistedPrismApp.Controllers
{
    public class VolumeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Calculate(double Ainner, double Aouter, double h, double k, double theta)
        {
            // Convert degrees to radians
            double thetaRad = theta * (Math.PI / 180);

            double volume = (Ainner - Aouter) * h * (1 + k * Math.Sin(thetaRad));

            ViewBag.Result = volume;
            return View("Index");
        }
    }
}