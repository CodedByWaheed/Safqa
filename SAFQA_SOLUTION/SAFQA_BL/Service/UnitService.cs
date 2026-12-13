using SAFQA_BL.Interface;
using SAFQA_BL.Models;
using SAFQA_DL.Interfaces;

namespace SAFQA_BL.Services;

public class UnitService : IUnitService
{
    private readonly IUnitRepository _unitRepository;

    public UnitService(IUnitRepository unitRepository)
    {
        _unitRepository = unitRepository;
    }

    public async Task<List<UnitModel>> GetActiveAsync()
    {
        var units = await _unitRepository.GetActiveAsync();

        return units.Select(unit => new UnitModel
        {
            UnitId = unit.UnitId,
            UnitName = unit.UnitName,
            UnitSymbol = unit.UnitSymbol
        }).ToList();
    }
}