using System.Collections.Generic;
using System;

public abstract class BaseSectionModel : ISectionModel
{
    public event Action<int> OnNotificationCountChanged;
    public int NotificationCount { get; protected set; }

    public List<Deal> Deals {  get; protected set; }

    public void AddDeal(Deal deal)
    {
        Deals.Add(deal);
        AddNotification();
    }

    public void RemoveDeal(Deal deal)
    {
        Deals.Remove(deal);
    }

    public void AddNotification()
    {
        NotificationCount++;
        OnNotificationCountChanged?.Invoke(NotificationCount);
    }

    public void RemoveNotification()
    {
        NotificationCount--;
        OnNotificationCountChanged?.Invoke(NotificationCount);
    }
}
