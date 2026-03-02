using EmpMgmtSys.Core.Models;

namespace EmpMgmtSys.Core.Interfaces;

public interface ILetterRepository
{
    Task<Letter?> GetByIdAsync(int id);
    Task<IEnumerable<Letter>> GetByUserIdAsync(int userId);
    Task<IEnumerable<Letter>> GetAllAsync();
    Task<int> CreateAsync(Letter letter);
}
