using SAFQA_DL.Models;

namespace SAFQA_DL.Interfaces;

public interface IUnitRepository
{
    Task<List<UnitDataModel>> GetActiveAsync();
}