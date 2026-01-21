using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace InterviewMistakes.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InterviewMistakesController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetAllInterviewMistakesOfStudent()
        {
            string[] mistakesOfStudent = new string[] { "a", "b", "c"};
            return Ok(mistakesOfStudent);
        }
    }
}
