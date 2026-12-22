using ClinicSystem.DTOs.Patient;
using ClinicSystem.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ClinicSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PatientsController(IPatientService patientService) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PatientDto>>> GetAll(CancellationToken ct = default)
        {
            var result = await patientService.GetAllAsync(ct);
            return Ok(result);
        }

        [HttpGet("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<PatientDto>> GetById(int id , CancellationToken ct = default)
        {
            var result = await patientService.GetByIdAsync(id, ct);
            return result is not null ? Ok(result) : NotFound();
        }

        [HttpPost]
        public async Task<ActionResult<PatientDto>> Create(CreatePatientDto dto , CancellationToken ct = default)
        {
            var result = await patientService.CreateAsync(dto, ct);
            return CreatedAtAction("GetById", new { id = result.Id }, result);
        }

        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(int id , UpdatePatientDto dto , CancellationToken ct = default)
        {
            var result = await patientService.UpdateAsync(id, dto, ct);
            return result ? NoContent() : NotFound();
        }

        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id , CancellationToken ct = default)
        {
            var result = await patientService.DeleteAsync(id, ct);
            return result ? NoContent() : NotFound();

        }

    }
}
