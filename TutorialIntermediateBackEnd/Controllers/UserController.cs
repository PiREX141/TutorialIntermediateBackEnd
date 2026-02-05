using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TutorialIntermediateBackEnd.Models;

namespace TutorialIntermediateBackEnd.Controllers
{
    // POST
    // https://urllocalhost/api/v1/user
    [Route("api/v1/user")]
    [ApiController]
    public class UserController : ControllerBase
    {
        [HttpPost("submit-user")]
        public IActionResult PostDataUser([FromBody] UserModel requestUser)
        {
            
            if(ModelState.IsValid == false)
            {
                return BadRequest("Data tidak valid");
            }
            
            return Ok(requestUser);
        }
    }
}
