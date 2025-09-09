using AZ_AI_Vision_DetectObjects.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AZ_AI_Vision_DetectObjects.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AnalysisController(IVisionService visionService) : ControllerBase
    {
        [HttpPost("DetectObjects")]
        public async Task<IActionResult> DetectObjects([FromBody] string imageUrl)
        {
            var json = await visionService.DetectObjectsAsync(imageUrl);
            return Content(json, "application/json");
        }
    }
}
