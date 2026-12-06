using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Assessment.Controllers
{
    public class MemberController : Controller
    {
        [HttpGet("test/{id}/{otherId}")]
        public IActionResult Search(int id, int otherId)
        {
            return View();
        }
        public IActionResult Index()
        {
            return View();
        }
        ////baseUrl/test
        //[HttpGet("Test/{MemberId}")]
        //public IActionResult GetMemberById(int id)
        //{
        //    return View();
        //}
    }
}
