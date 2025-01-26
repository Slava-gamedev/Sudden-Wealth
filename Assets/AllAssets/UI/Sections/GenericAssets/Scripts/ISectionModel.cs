using System;

public interface ISectionModel
{
    public event Action<int> OnNotificationCountChanged;
    public int NotificationCount { get; }
    public void AddNotification();
    public void RemoveNotification();
}
