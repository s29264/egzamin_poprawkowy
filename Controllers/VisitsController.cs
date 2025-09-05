using Microsoft.AspNetCore.Mvc;
using s29264_egzamin.DTOs;
using s29264_egzamin.Services.Interfaces;

namespace s29264_egzamin.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VisitsController : ControllerBase
    {
        private readonly IVisitService _visitService;

        public VisitsController(IVisitService visitService)
        {
            _visitService = visitService;
        }

        [HttpPost]
        [ProducesResponseType(typeof(int), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> CreateVisit([FromBody] CreateVisitDto dto, CancellationToken ct)
        {
            if (!ModelState.IsValid)
                return ValidationProblem(ModelState);

            var id = await _visitService.CreateVisitAsync(dto, ct);
            return CreatedAtAction(nameof(CreateVisit), new { id }, id);
        }
    }
}
