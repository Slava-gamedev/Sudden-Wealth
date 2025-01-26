using System;
using System.Collections.Generic;

public class EmailSectionModel : ISectionModel
{
    public event Action<int> OnNotificationCountChanged;
    public int NotificationCount { get; private set; }

    public List<Deal> AvailableDeals;

    public EmailSectionModel()
    {
        AvailableDeals = new List<Deal>();
    }

    public void AddDeal(Deal deal)
    {
        AvailableDeals.Add(deal);
        AddNotification();
    }

    public void RemoveDeal(Deal deal)
    {
        AvailableDeals.Remove(deal);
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
