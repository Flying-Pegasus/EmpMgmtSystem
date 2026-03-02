using EmpMgmtSys.Core.Models;

namespace EmpMgmtSys.Core.Interfaces;

public interface IMessageRepository
{
    Task<Message?> GetByIdAsync(int id);
    Task<IEnumerable<Message>> GetInboxAsync(int userId);
    Task<IEnumerable<Message>> GetSentAsync(int userId);
    Task<IEnumerable<Message>> GetThreadAsync(int parentMessageId);
    Task<int> CreateAsync(Message message);
    Task MarkAsReadAsync(int id);
    Task ToggleStarAsync(int id);
    Task DeleteForReceiverAsync(int id);
    Task DeleteForSenderAsync(int id);
    Task<int> GetUnreadCountAsync(int userId);
}
