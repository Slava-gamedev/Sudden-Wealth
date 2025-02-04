using System.Collections.Generic;
using System;

public abstract class BaseSectionModel : ISectionModel
{
    public event Action<int> OnNotificationCountChanged;
    public int NotificationCount { get; protected set; }

    public abstract IReadOnlyList<Deal> Deals {  get;}

    public abstract void AddDeal(Deal deal);

    public abstract void RemoveDeal(Deal deal);

    public void AddNotification()
    {
        NotificationCount++;
        OnNotificationCountChanged?.Invoke(NotificationCount);
    }

    public void RemoveNotification()
    {
        if(NotificationCount -1 >= 0)
        {
            NotificationCount--;
        }
        OnNotificationCountChanged?.Invoke(NotificationCount);
    }
}
