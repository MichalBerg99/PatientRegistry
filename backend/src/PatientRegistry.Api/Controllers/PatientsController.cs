using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PatientRegistry.Api.Domain;
using PatientRegistry.Api.Dtos;
using PatientRegistry.Api.Services;

namespace PatientRegistry.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PatientsController(IPatientService patientService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<PatientResponse>>> GetAll(
        [FromQuery] string? search)
    {
        var patients = await patientService.GetAllAsync(search);
        return Ok(patients);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<PatientResponse>> GetById(Guid id)
    {
        var patient = await patientService.GetByIdAsync(id);
        return patient is null ? NotFound() : Ok(patient);
    }

    [HttpPost]
    public async Task<ActionResult<PatientResponse>> Create(CreatePatientRequest request)
    {
        try
        {
            var patient = await patientService.CreateAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = patient.Id }, patient);
        }
        catch (ArgumentException e)
        {
            return BadRequest(e.Message);
        }
    }

    [HttpPost("{patientId:guid}/conditions")]
    public async Task<ActionResult<PatientResponse>> AddCondition(Guid patientId, AddConditionRequest request)
    {
        try
        {
            var patient = await patientService.AddConditionAsync(patientId, request);
            return patient is null ? NotFound() : Ok(patient);
        }
        catch (ArgumentException e)
        {
            return BadRequest(e.Message);
        }

        catch (InvalidOperationException e)
        {
            return Conflict(e.Message);
        }
    }

    [HttpDelete("{patientId:guid}/conditions/{conditionId:guid}")]
    public async Task<IActionResult> RemoveCondition(Guid patientId, Guid conditionId)
    {
        var removed = await patientService.RemoveConditionAsync(patientId, conditionId);
        return removed ? NoContent() : NotFound();
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = nameof(Role.Admin))]
    public async Task<IActionResult> Delete(Guid id)
    {
        var result = await patientService.DeleteAsync(id);
        return result ? NoContent() : NotFound();
    }
}