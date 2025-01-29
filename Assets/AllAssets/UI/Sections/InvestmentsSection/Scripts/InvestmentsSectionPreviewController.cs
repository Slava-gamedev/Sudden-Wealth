using System.Collections.Generic;
using UnityEngine;

public interface IInvestmentsSectionPreviewController : IBaseSectionPreviwController
{
}

public class InvestmentsSectionPreviewController : BaseSectionPreviewController, IInvestmentsSectionPreviewController
{
    private InvestmentsContent _currentContent;
    public InvestmentsSectionPreviewController(IUIManager uIManager, ISectionContentFactory contentFactory,
        IDealOptionFactory dealOptionFactory, IGameManager gameManager) 
        : base(uIManager, contentFactory, dealOptionFactory, gameManager)
    {
    }

    protected override void OpenContent(Deal deal, DealOptionView optionView)
    {
        if (_currentContent == null)
        {
            _currentContent = _contentFactory.CreateInvestmentsContent(_view.GetContentParent());
        }
        int expectedRevenueNumber = CalculateDealRevenue(deal);

        string downpayment = "Downpayment: " + deal.FinancialInfo.DownPayment;
        string expectedRevenue = "Expected revenue: " + (expectedRevenueNumber);
        string timeTillProfit = "Time till Profit: " + deal.FinancialInfo.SecondsToPayment + " seconds";
        string author = "Author: " + deal.TextInfo.DealAuthor;

        MarkDealAsRead(deal, optionView);
        _currentContent.SetTitleText(deal.TextInfo.DealTitle);
        //_currentContent.Set(deal.TextInfo.LongDescription);
        _currentContent.SetDownpaymentText(downpayment);
        _currentContent.SetRevenueText(expectedRevenue);
        _currentContent.SetRemainingTimeText(timeTillProfit);
        _currentContent.SetAuthorText(author);
    }

    protected override void Release()
    {
    }

    private int CalculateDealRevenue(Deal deal)
    {
        float multiplier = deal.FinancialInfo.ProfitPercentage / 100f;
        int addition = (int)(deal.FinancialInfo.DownPayment * multiplier);
        int expectedRevenueNumber = deal.FinancialInfo.DownPayment + addition;
        return expectedRevenueNumber;
    }
}
