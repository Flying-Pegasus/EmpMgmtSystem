using System;

namespace EmpMgmtSys.Web.Services;

public class NotificationState
{
    public int UnreadAnnouncements { get; set; }
    public int UnreadLeaves { get; set; }
    public int UnreadLetters { get; set; }
    public int UnreadProfileEdits { get; set; }
    public int UnreadMessages { get; set; }

    public event Action? OnChange;
    public void NotifyStateChanged() => OnChange?.Invoke();
}
