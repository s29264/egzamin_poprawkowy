using Microsoft.AspNetCore.Mvc;
using s29264_egzamin.DTOs;
using s29264_egzamin.Services.Interfaces;

namespace s29264_egzamin.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PatientsController : ControllerBase
    {
        private readonly IPatientService _patientService;

        public PatientsController(IPatientService patientService)
        {
            _patientService = patientService;
        }

        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(PatientDetailsDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetPatientWithVisits([FromRoute] int id, CancellationToken ct)
        {
            var dto = await _patientService.GetPatientDetailsAsync(id, ct);
            return Ok(dto);
        }
    }
}
