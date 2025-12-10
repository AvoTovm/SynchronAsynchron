using Microsoft.AspNetCore.Mvc;
using ServiceA.Messaging;

namespace ServiceA.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EventsController : ControllerBase
    {
        private readonly MessagePublisher _publisher;

        public EventsController()
        {
            _publisher = new MessagePublisher();
        }

        [HttpGet("send")]
        public IActionResult SendEvent([FromQuery] string msg = "Hello from A async!")
        {
            _publisher.Publish(msg);
            return Ok("Event sent to RabbitMQ!");
        }
    }
}
