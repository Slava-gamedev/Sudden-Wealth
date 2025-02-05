using UnityEngine;

public interface IInvestmentsSectionPreviewController : IBaseSectionPreviewController
{
}

public class InvestmentsSectionPreviewController : BaseSectionPreviewController<InvestmentsSectionModel>, IInvestmentsSectionPreviewController
{
    private InvestmentsContent _currentContent;
    private Deal _currentDeal;

    public InvestmentsSectionPreviewController(IUIManager uIManager, ISectionContentFactory contentFactory,
        IDealOptionFactory dealOptionFactory, IGameManager gameManager)
        : base(uIManager, contentFactory, dealOptionFactory, gameManager)
    {
    }

    protected override void OpenContent(Deal deal, DealOptionView optionView)
    {
        UnsubscribeFromContentEvents();

        _currentDeal = deal;

        if (_currentContent == null)
        {
            _currentContent = _contentFactory.CreateInvestmentsContent(_view.GetContentParent());
        }

        SetContentText();
        TryGetRevenue();
        MarkDealAsRead(deal, optionView);
        SubscribeToContentEvents();
    }

    protected override void Release()
    {
        UnsubscribeFromContentEvents();
        UnsubscribeFromEvents();
    }

    protected override void SubscribeToContentEvents()
    {
        if (_currentDeal != null)
        {
            GameTimer timer = _model.GetCorrespondingTimer(_currentDeal);
            timer.OnTimeChanged += UpdateTimeTillRevenueText;
            timer.OnTimerEnd += OnTimerEnd;
        }
    }

    protected override void UnsubscribeFromContentEvents()
    {
        if (_currentDeal != null)
        {
            GameTimer timer = _model.GetCorrespondingTimer(_currentDeal);
            timer.OnTimeChanged -= UpdateTimeTillRevenueText;
            timer.OnTimerEnd -= OnTimerEnd;
        }
    }

    private int CalculateDealRevenue(Deal deal)
    {
        double multiplier = deal.FinancialInfo.ProfitPercentage / 100d;
        int addition = (int)(deal.FinancialInfo.DownPayment * multiplier);
        int expectedRevenueNumber = deal.FinancialInfo.DownPayment + addition;
        return expectedRevenueNumber;
    }

    private void UpdateTimeTillRevenueText(int minutes, int seconds)
    {
        string formattedTime = string.Format("{0:D2}:{1:D2}", minutes, seconds);
        string remainingTime = "Time left: " + formattedTime;
        _currentContent.SetRemainingTimeText(remainingTime);
    }

    private void SetContentText()
    {
        int currentRevenue = GetCurrentRevenueNumber(_currentDeal);

        string responseHeaderText = "Response: ";
        string downpayment = "Downpayment: " + _currentDeal.FinancialInfo.DownPayment;
        string expectedRevenue = "Revenue: " + (currentRevenue);
        string timeTillProfit = "Time left: " + _currentDeal.FinancialInfo.SecondsToPayment;
        string author = "Author: " + _currentDeal.TextInfo.DealAuthor;
        string response = responseHeaderText + _currentDeal.TextInfo.Response;
        string title = _currentDeal.TextInfo.DealTitle;

        _currentContent.SetTitleText(title);
        _currentContent.SetDownpaymentText(downpayment);
        _currentContent.SetRevenueText(expectedRevenue);
        _currentContent.SetRemainingTimeText(timeTillProfit);
        _currentContent.SetAuthorText(author);

        if (_currentDeal.FinancialInfo.SecondsToPayment == 0)
        {
            _currentContent.SetResponseText(response);
        }
        else
        {
            _currentContent.SetResponseText(responseHeaderText);
        }
    }

    private int GetCurrentRevenueNumber(Deal deal)
    {
        int expectedRevenue = CalculateDealRevenue(deal);
        int time = deal.FinancialInfo.SecondsToPayment;
        bool isScam = deal.IsScam;
        int downpayment = deal.FinancialInfo.DownPayment;
        int realRevenue = (time == 0 && isScam) ? -downpayment : expectedRevenue;
        return realRevenue;
    }

    private void OnTimerEnd()
    {
        int expectedRevenue = CalculateDealRevenue(_currentDeal);
        if (!_currentDeal.IsScam)
        {
            _currentDeal.CollectedRevenue = true;
            _gameManager.IncreaseMoney(expectedRevenue);
        }
        else
        {
            string realRevenue = "Revenue: " + (-_currentDeal.FinancialInfo.DownPayment);
            _currentContent.SetRevenueText(realRevenue);
        }
        string response = "Response: " + _currentDeal.TextInfo.Response;
        _currentContent.SetResponseText(response);

        _model.RemoveNotification();
        _currentDeal.WasRead = true;
    }

    private void TryGetRevenue()
    {
        int expectedRevenue= CalculateDealRevenue(_currentDeal);
        bool collectedMoney = _currentDeal.CollectedRevenue;
        int timeLeft = _currentDeal.FinancialInfo.SecondsToPayment;
        bool isScam = _currentDeal.IsScam;

        if (timeLeft == 0 && !collectedMoney && !isScam)
        {
            _currentDeal.CollectedRevenue = true;
            _gameManager.IncreaseMoney(expectedRevenue);
        }
    }
}
