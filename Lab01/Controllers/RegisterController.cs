using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Lab01.Models;
using System;
using System.IO;
using Microsoft.AspNetCore.Hosting;

namespace Lab01.Controllers
{
    public class RegisterController : Controller
    {
        private readonly IWebHostEnvironment hosting;

        public RegisterController(IWebHostEnvironment _hosting)
        {
            hosting = _hosting;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult XuLy(PersonViewModel m, IFormFile FHinh)
        {
            if (FHinh != null && FHinh.Length > 0)
            {
                string filename = Guid.NewGuid().ToString()
                                  + Path.GetExtension(FHinh.FileName);

                string folderPath = Path.Combine(hosting.WebRootPath, "images");

                string fullPath = Path.Combine(folderPath, filename);

                using (var stream = new FileStream(fullPath, FileMode.Create))
                {
                    FHinh.CopyTo(stream);
                }

                m.Picture = filename;
            }

            return View(m);
        }
    }
}