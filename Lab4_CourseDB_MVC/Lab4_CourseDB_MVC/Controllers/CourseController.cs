using Microsoft.AspNetCore.Mvc;
using Service;

namespace Lab4_CourseDB_MVC.Controllers
{
    public class CourseController : Controller
    {
        private readonly ICourseService _courseService;

        public CourseController(ICourseService courseService)
        {
            _courseService = courseService;
        }

        public IActionResult Report1()
        {
            ViewBag.Adv01 = _courseService.GetAdv01();
            ViewBag.Adv02 = _courseService.GetAdv02();
            ViewBag.Adv03 = _courseService.GetAdv03();
            return View();
        }


        public IActionResult Report2()
        {
            ViewBag.Adv04 = _courseService.GetAdv04();
            ViewBag.Adv05 = _courseService.GetAdv05();
            ViewBag.Adv06 = _courseService.GetAdv06();
            return View();
        }

        public IActionResult Report3()
        {
            ViewBag.Adv07 = _courseService.GetAdv07();
            ViewBag.Adv08 = _courseService.GetAdv08();
            ViewBag.Adv09 = _courseService.GetAdv09();
            return View();
        }
    }
}
