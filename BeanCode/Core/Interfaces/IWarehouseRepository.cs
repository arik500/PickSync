using BeanCode.Core.DTOs;
using BeanCode.Core.Entity;

namespace BeanCode.Core.Interfaces
{
    public interface IWarehouseRepository : IRepository<WarehousePart>
    {
        Task<List<WarehousePart>> GetAllActiveAsync();
        Task UpdateRangeAsync(List<WarehousePart> entitys);
        Task<List<WarehousePart>> FindRangeByIdAsync(IEnumerable<int> ids);
        Task<List<ReceiptDisplayDto>> GetAllForDisplay();
    }
}
