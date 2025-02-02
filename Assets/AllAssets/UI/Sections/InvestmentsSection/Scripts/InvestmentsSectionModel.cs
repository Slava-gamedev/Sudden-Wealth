using System.Collections.Generic;
using System.Linq;

public class InvestmentsMapper
{
    public Deal Deal;
    public GameTimer GameTimer;
}

public class InvestmentsSectionModel : BaseSectionModel
{
    private Dictionary<Deal, GameTimer> _dictionary;

    public InvestmentsSectionModel()
    {
        _dictionary = new Dictionary<Deal, GameTimer>();
    }

    public override IReadOnlyList<Deal> Deals { get => _dictionary.Keys.ToList(); }

    public override void AddDeal(Deal deal)
    {
        GameTimer timer = new GameTimer(deal.FinancialInfo.SecondsToPayment);
        timer.StartTimer();
        _dictionary.Add(deal, timer);
        AddNotification();
    }

    public override void RemoveDeal(Deal deal)
    {
        _dictionary.Remove(deal);
    }

    public GameTimer GetCorrespondingTimer(Deal deal)
    {
        _dictionary.TryGetValue(deal, out var timer);
        return timer;
    }
}
