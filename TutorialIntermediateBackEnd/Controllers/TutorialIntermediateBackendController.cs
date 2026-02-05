using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace TutorialIntermediateBackEnd.Controllers
{
    [Route("api/v1/tutorial-intermediate-backend")]
    [ApiController]
    public class TutorialIntermediateBackendController : ControllerBase
    {
        // GET: api/<TutorialIntermediateBackendController>
        [HttpGet("example")]
        public IActionResult Get()
        {
            return Ok("Hello World from API");
        }

       
    }
}
