using System.Collections.Generic;

public class EmailSectionModel : BaseSectionModel
{
    private readonly List<Deal> _deals;
    public EmailSectionModel()
    {
        _deals = new List<Deal>();
    }

    public override IReadOnlyList<Deal> Deals { get => _deals; }

    public override void AddDeal(Deal deal)
    {
        _deals.Add(deal);
        AddNotification();
    }

    public override void RemoveDeal(Deal deal)
    {
        _deals.Remove(deal);
    }
}
