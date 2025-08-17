using Microsoft.AspNetCore.Mvc;

namespace go_track12233.Controllers
{
	public class VisitController : Controller
	{
		public IActionResult Index()
		{
			return View();
		}
		public IActionResult new_visits_company(){
            return View();
		}
        public IActionResult new_visits_projectAdmin(){
            return View();
        }

	}
}
