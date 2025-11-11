using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TokenManagementAPI.Helpers;

namespace TokenManagementAPI.Controllers
{
    public class BaseController : ControllerBase
    {
        [NonAction]
        protected int GetUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int userId))
            {
                throw new UnauthorizedAccessException("User ID not found in claims or invalid format.");
            }
            return userId;
        }
        [NonAction]
        protected int GetSessionTokenId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.UserData);
            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int userId))
            {
                throw new UnauthorizedAccessException("User ID not found in claims or invalid format.");
            }
            return userId;
        }
        [NonAction]
        protected NotFoundObjectResult NotFound(string Message = null)
        {
            return base.NotFound(new DefaultErrorResponse() { Success = false, Error = Message ?? "Record not found" });
        }
        //public new ActionResult<DefaultErrorResponseExtended> BadRequest([ActionResultObjectValue] ModelStateDictionary modelState)
        //{
        //    return base.BadRequest(modelState);
        //}
    }
}
