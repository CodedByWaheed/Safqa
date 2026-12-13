using SAFQA_BL.Models;

namespace SAFQA_BL.Interface;

public interface IUnitService
{
    Task<List<UnitModel>> GetActiveAsync();
}