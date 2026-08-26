using Microsoft.AspNetCore.Mvc;
using RecreationFacilityPlatform.Api.DTOs;
using RecreationFacilityPlatform.Api.Services;

namespace RecreationFacilityPlatform.Api.Controllers;

[ApiController]
[Route("api/inspections")]
public class InspectionsController : ControllerBase
{
    private readonly IInspectionService _inspectionService;
    public InspectionsController(IInspectionService inspectionService) => _inspectionService = inspectionService;

    [HttpGet("templates")]
    public async Task<ActionResult<List<InspectionTemplateDto>>> GetTemplates([FromQuery] int? categoryId)
        => Ok(await _inspectionService.GetTemplatesAsync(categoryId));

    [HttpGet]
    public async Task<ActionResult<List<InspectionDto>>> GetInspections([FromQuery] int? assetId)
        => Ok(await _inspectionService.GetInspectionsAsync(assetId));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<InspectionDto>> GetInspection(int id)
    {
        var inspection = await _inspectionService.GetInspectionAsync(id);
        return inspection is null ? NotFound() : Ok(inspection);
    }

    /// <summary>
    /// Submit a completed inspection with checklist results. The overall Pass/Fail/
    /// NeedsAttention result is computed server-side from the checklist answers - a
    /// Fail on any item automatically opens a high-priority follow-up work order.
    /// </summary>
    [HttpPost]
    public async Task<ActionResult> SubmitInspection(SubmitInspectionDto dto)
    {
        var inspection = await _inspectionService.SubmitInspectionAsync(dto);
        return CreatedAtAction(nameof(GetInspection), new { id = inspection.Id }, inspection);
    }
}
