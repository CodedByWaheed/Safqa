using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SAFQA_BL.Interface;

namespace SAFQA_API.Controllers;

[ApiController]
[Route("api/v1/units")]
[AllowAnonymous]
public class UnitsController : ControllerBase
{
    private readonly IUnitService _unitService;

    public UnitsController(IUnitService unitService)
    {
        _unitService = unitService;
    }

    [HttpGet]
    public async Task<IActionResult> GetUnits()
    {
        var units = await _unitService.GetActiveAsync();

        var response = units.Select(unit => new UnitResponseDto(
            unit.UnitId,
            unit.UnitName,
            unit.UnitSymbol
        ));

        return Ok(response);
    }
}