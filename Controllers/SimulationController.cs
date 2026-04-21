using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SimulationAPI.DTO;
using SimulationAPI.Services;

namespace SimulationAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SimulationController : ControllerBase
    {
        private readonly IAIService aiService;

        public SimulationController(IAIService _aiService)
        {
            aiService = _aiService;
        }

        [HttpPost("Extract")]
        public async Task<IActionResult> ExtractSimulationData([FromBody] ChatRequestDto request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.Message))
                return BadRequest("Message cannot be empty.");

            try
            {
                var result = await aiService.ExtractSimulationData(request.Message);

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    error = "An error occurred while processing the request.",
                    details = ex.Message
                });
            }
        }
        [HttpPost("Analyze")]
        public async Task<IActionResult> Analyze([FromBody] SimulationAnalysisDto dto)
        {
            if (dto == null)
                return BadRequest();

            try
            {var result = await aiService.AnalyzeSimulation(dto);

                return Ok(new { advice = result });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    error = "An error occurred while processing the request.",
                    details = ex.Message
                });
            }
        }
    }
}
