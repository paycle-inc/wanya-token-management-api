using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using TokenManagementAPI.Helpers;

namespace TokenManagementAPI.Controllers
{
    public class ErrorController : BaseController
    {
        [Route("/error")]
        [ApiExplorerSettings(IgnoreApi = true)]
        public ActionResult HandleError()
        {
            var context = HttpContext.Features.Get<IExceptionHandlerFeature>();
            string error;
            int code;
            if (context == null || context.Error == null)
            {
                error = "An unknown error occurred.";
                code = 500; // Internal Server Error
            }
            else
            {
                error = "An unknown error occurred.";
                code = 500; // Internal Server Error
            }
            return StatusCode(code, new DefaultErrorResponse { Success = false, Error = error });
        }
    }
}
