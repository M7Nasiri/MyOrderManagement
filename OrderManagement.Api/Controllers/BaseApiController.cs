using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace OrderManagement.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public abstract class BaseApiController : ControllerBase
    {
        protected Guid CurrentUserId
        {
            get
            {
                if (HttpContext.Items.TryGetValue("UserId", out var id) && id is Guid guid)
                {
                    return guid;
                }
                throw new UnauthorizedAccessException("Invalid user");
            }
        }
    }
}
