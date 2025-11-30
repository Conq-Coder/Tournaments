using Application;
using Application.Abstractions;
using Application.DTO;
using Microsoft.AspNetCore.Mvc;

namespace TournamentsApi.Controllers
{
    [ApiController]
    [Route("events")]
    public class EventsController(IEventCreateService _eventCreate, IEventService eventService) : ControllerBase
    {
        
       

        [HttpGet]
        public async Task<IActionResult> GetEvents(
            [FromQuery] string? type,
            [FromQuery] string? status,
            [FromQuery] string? sort,
            [FromQuery] int limit,
            [FromQuery] int page,
            [FromQuery] string? search)
        {
            if (limit <= 0 || page <= 0)
                return BadRequest("limit and page must be positive numbers");

            var query = new EventQueryParameters
            {
                Type = type,
                Status = status,
                Sort = sort,
                Limit = limit,
                Page = page,
                Search = search
            };

            var result = await eventService.GetEventsAsync(query);

            return Ok(result);
        }

        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> CreateEvent([FromForm] CreateEventDto dto)
        {
            var result = await _eventCreate.CreateEventAsync(dto);
            if (result)
            {
                return Ok(true); // соответствует твоему TResponse
            }
            return BadRequest(false);
        }
    }
}
