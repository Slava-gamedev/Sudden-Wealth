using System.Collections.Generic;
using UnityEngine;

public interface IEmailSectionPreviewController : IBaseSectionPreviwController
{
}

public class EmailSectionPreviewController : BaseSectionPreviewController , IEmailSectionPreviewController
{
    private readonly IDealGenerator _dealGenerator;
    private EmailContent _currentContent;

    public EmailSectionPreviewController(IUIManager uIManager, ISectionContentFactory contentFactory,
        IDealOptionFactory dealOptionFactory, IGameManager gameManager, IDealGenerator dealGenerator)
        : base (uIManager, contentFactory, dealOptionFactory, gameManager)
    {
        _dealGenerator = dealGenerator;
    }


    protected override void OpenContent(Deal deal, DealOptionView optionView)
    {
        if (_currentContent == null)
        {
            _currentContent = _contentFactory.CreateEmailContent(_view.GetContentParent());
        }

        string downpayment = "Downpayment: " + deal.FinancialInfo.DownPayment;
        string profitPercentage = "Profit percent: " + deal.FinancialInfo.ProfitPercentage;
        string timeTillProfit = "Time till Profit: " + deal.FinancialInfo.SecondsToPayment + " seconds";
        string author = "Author: " + deal.TextInfo.DealAuthor;

        MarkDealAsRead(deal, optionView);
        _currentContent.SetTitle(deal.TextInfo.DealTitle);
        _currentContent.SetDescription(deal.TextInfo.LongDescription);
        _currentContent.SetDownpayment(downpayment);
        _currentContent.SetProfitPercentage(profitPercentage);
        _currentContent.SetTimeTillProfitText(timeTillProfit);
        _currentContent.SetAuthorText(author);

        SubscribeToContentEvents();
    }

    

    protected override void SubscribeToEvents()
    {
        base.SubscribeToEvents();
        _dealGenerator.OnDealGenerated += AddDealOption;
    }

    protected override void UnsubscribeFromEvents()
    {
        base.UnsubscribeFromEvents();
        _dealGenerator.OnDealGenerated -= AddDealOption;
    }

    protected override void Release()
    {
        UnsubscribeFromContentEvents();
        UnsubscribeFromEvents();
    }

    private void OnAcceptedDeal()
    {
        Debug.Log("accepted the deal");
    }

    private void OnDeclinedDeal()
    {
        Debug.Log("declined the deal");
    }

    private void UnsubscribeFromContentEvents()
    {
        if (_currentContent != null)
        {
            _currentContent.OnAccept -= OnAcceptedDeal;
            _currentContent.OnDecline -= OnDeclinedDeal;
        }
    }

    private void SubscribeToContentEvents()
    {
        if (_currentContent != null)
        {
            _currentContent.OnAccept += OnAcceptedDeal;
            _currentContent.OnDecline += OnDeclinedDeal;
        }
    }
}
