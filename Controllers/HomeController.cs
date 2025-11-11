using Microsoft.AspNetCore.Mvc;

namespace TokenManagementAPI.Controllers
{
    public class HomeController : BaseController
    {
        [Route("/"), HttpGet]
        public string Index()
        {
            return "Token Management API is running!";
        }
    }
}
