using EmpMgmtSys.Core.Models;

namespace EmpMgmtSys.Core.Interfaces;

public interface IAnnouncementRepository
{
    Task<Announcement?> GetByIdAsync(int id);
    Task<IEnumerable<Announcement>> GetAllActiveAsync();
    Task<int> CreateAsync(Announcement announcement);
    Task UpdateAsync(Announcement announcement);
    Task DeactivateAsync(int id);
}
