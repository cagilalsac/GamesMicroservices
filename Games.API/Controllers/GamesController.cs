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

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var response = await _mediator.Send(new GameQueryRequest());
            var list = await response.ToListAsync();
            if (list.Any())
                return Ok(list);
            return NoContent();
        }

        [HttpPost]
        [Route("[action]")]
        public async Task<IActionResult> GetFiltered(GameQueryRequest request)
        {
            var response = await _mediator.Send(request);
            var list = await response.ToListAsync();
            if (list.Any())
                return Ok(list);
            return NoContent();
        }

        [HttpPost]
        public async Task<IActionResult> Post(GameAddRequest request)
        {
            if (ModelState.IsValid)
            { 
                var response = await _mediator.Send(request);
                if (response.IsSuccessful)
                    return Ok(response);
                ModelState.AddModelError("", response.Message);
            }
            return BadRequest(ModelState);
        }

        [HttpPut]
        public async Task<IActionResult> Put(GameUpdateRequest request)
        {
            if (ModelState.IsValid)
            {
                var response = await _mediator.Send(request);
                if (response.IsSuccessful)
                    return Ok(response);
                ModelState.AddModelError("", response.Message);
            }
            return BadRequest(ModelState);
        }

        [HttpDelete]
        public async Task<IActionResult> Delete(int id)
        {
            if (ModelState.IsValid)
            {
                var response = await _mediator.Send(new GameRemoveRequest { Id = id });
                if (response.IsSuccessful)
                    return Ok(response);
                ModelState.AddModelError("", response.Message);
            }
            return BadRequest(ModelState);
        }
    }
}
