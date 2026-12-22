using ClinicSystem.DTOs.Clinic;
using ClinicSystem.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ClinicSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClinicsController(IClinicService clinicService) : ControllerBase
    {
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<ClinicDto>>> GetAll(CancellationToken ct = default)
        {
            var result = await clinicService.GetAllAsync(ct);
            return Ok(result);
        }

        [HttpGet("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ClinicDto>> GetById(int id, CancellationToken ct = default)
        {
            var result = await clinicService.GetByIdAsync(id, ct);
            if (result is null) return NotFound();
            return Ok(result);
        }

        [HttpPost]
        public async Task<ActionResult<ClinicDto>> Create(CreateClinicDto dto, CancellationToken ct = default)
        {
            var result = await clinicService.CreateAsync(dto, ct);
            return CreatedAtAction("GetById", new {id = result.Id}, result);
        }

        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(int id , UpdateClinicDto dto , CancellationToken ct = default)
        {
            var result = await clinicService.UpdateAsync(id, dto, ct);
            return result ? NoContent() : NotFound();
        }

        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id, CancellationToken ct = default)
        {
            var result = await clinicService.DeleteAsync(id, ct);
            return result ? NoContent() : NotFound();
        }


        [HttpPatch("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateStatus(int id, UpdateClinicStatusDto dto ,CancellationToken ct = default)
        {
            var result = await clinicService.SetStatusAsync(id, dto ,ct);
            return result ? NoContent() : NotFound();
        }
    }
}
