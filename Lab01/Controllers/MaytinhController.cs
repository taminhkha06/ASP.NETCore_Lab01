using Microsoft.AspNetCore.Mvc;
using Lab01.Models;

namespace Lab01.Controllers
{
    public class MayTinhController : Controller
    {
        public IActionResult Index()
        {
            return View(new MayTinhModel());
        }

        [HttpPost]
        public IActionResult XuLy(MayTinhModel mt)
        {
            double ketqua = 0 ;

            switch (mt.PhepTinh)
            {
                case "+": ketqua = mt.So1 + mt.So2; break;
                case "-": ketqua = mt.So1 - mt.So2; break;
                case "*": ketqua = mt.So1 * mt.So2; break;
                case "/":
                    if (mt.So2 == 0 )
                    {
                        ViewBag.KQ = "Không thể chia cho 0";
                        return View("Index", mt);
                    }
                    ketqua = mt.So1 / mt.So2;
                    break;
            }

            ViewBag.KQ = ketqua;
            return View("Index", mt);
        }
    }
}