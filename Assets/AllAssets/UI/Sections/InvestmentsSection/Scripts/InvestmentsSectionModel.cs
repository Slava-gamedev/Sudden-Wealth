using System;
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
        Action action = () => { OnEndTimer(deal, timer); };
        timer.OnTimerEnd += action;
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

    public void StopAllTimers()
    {
        List<GameTimer> allTimers = _dictionary.Values.ToList();

        foreach (var timer in allTimers)
        {
            timer.StopTimer();
        }
    }

    private void OnEndTimer(Deal deal, GameTimer timer)
    {
        timer.OnTimerEnd = null;
        timer.OnTimeChanged = null;

        deal.FinancialInfo.SecondsToPayment = 0;

        if (deal.WasRead && !deal.CollectedRevenue)
        {
            deal.WasRead = false;
            AddNotification();
        }
    }
}
