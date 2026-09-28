using Microsoft.AspNetCore.Mvc;
using q5.Models;

namespace SimpleInterestAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SimpleInterestController : ControllerBase
    {
        [HttpPost]
        public IActionResult Calculate(SimpleInterest model)
        {
            return Ok(model);
        }
    }
}