using Microsoft.AspNetCore.Mvc;
using ServiceA.Services;

namespace ServiceA.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TestFromAController : ControllerBase
    {
        private readonly BServiceClient _client;

        public TestFromAController(BServiceClient client)
        {
            _client = client;
        }

        [HttpGet("call-b")]
        public async Task<IActionResult> CallB()
        {
            var result = await _client.GetHelloAsync();
            return Ok(new { fromB = result });
        }
    }
}
