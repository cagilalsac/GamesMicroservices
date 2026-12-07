using Games.APP.Features.Games;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Games.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GamesController : ControllerBase
    {
        private readonly IMediator _mediator;

        public GamesController(IMediator mediator)
        {
            _mediator = mediator;
        }

        //[HttpGet]
        //public async Task<IActionResult> Get()
        //{
        //    var response = await _mediator.Send(new GameQueryRequest());
        //    var list = await response.ToListAsync();
        //    if (list.Any())
        //        return Ok(list);
        //    return NoContent();
        //}

        [HttpGet("{title}")]
        public async Task<IActionResult> Get(string title)
        {
            var response = await _mediator.Send(new GameQueryRequest()
            {
                Title = title
            });
            var list = await response.ToListAsync();
            if (list.Any())
                return Ok(list);
            return NoContent();
        }
    }
}
