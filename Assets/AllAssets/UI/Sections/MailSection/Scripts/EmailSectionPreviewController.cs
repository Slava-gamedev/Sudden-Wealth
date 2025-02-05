using UnityEngine;

public interface IEmailSectionPreviewController : IBaseSectionPreviewController
{
}

public class EmailSectionPreviewController : BaseSectionPreviewController<EmailSectionModel>, IEmailSectionPreviewController
{
    private readonly IDealGenerator _dealGenerator;
    private readonly ISectionManager _sectionManager;
    private EmailContent _currentContent;
    private DealOptionView _currentOptionView;
    private Deal _currentDeal;

    public EmailSectionPreviewController(IUIManager uIManager, ISectionContentFactory contentFactory,
        IDealOptionFactory dealOptionFactory, IGameManager gameManager, IDealGenerator dealGenerator,
        ISectionManager sectionManager)
        : base(uIManager, contentFactory, dealOptionFactory, gameManager)
    {
        _dealGenerator = dealGenerator;
        _sectionManager = sectionManager;
    }


    protected override void OpenContent(Deal deal, DealOptionView optionView)
    {
        if (_currentContent == null)
        {
            _currentContent = _contentFactory.CreateEmailContent(_view.GetContentParent());
        }
        _currentOptionView = optionView;
        _currentDeal = deal;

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

        UnsubscribeFromContentEvents();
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
        if (CanAffordDeal(_currentDeal))
        {
            _currentDeal.WasRead = false;
            _gameManager.ReduceMoney(_currentDeal.FinancialInfo.DownPayment);
            _sectionManager.TransferDealToInvestments(_currentDeal);
            EraseDeal();
        }
    }

    private void OnDeclinedDeal()
    {
        EraseDeal();
    }

    protected override void UnsubscribeFromContentEvents()
    {
        if (_currentContent != null)
        {
            _currentContent.OnAccept -= OnAcceptedDeal;
            _currentContent.OnDecline -= OnDeclinedDeal;
        }
    }

    protected override void SubscribeToContentEvents()
    {
        if (_currentContent != null)
        {
            _currentContent.OnAccept += OnAcceptedDeal;
            _currentContent.OnDecline += OnDeclinedDeal;
        }
    }

    private void EraseDeal()
    {
        GameObject.Destroy(_currentContent.gameObject);
        GameObject.Destroy(_currentOptionView.gameObject);
        _model.RemoveDeal(_currentDeal);
    }

    private bool CanAffordDeal(Deal deal)
    {
        int downPayment= deal.FinancialInfo.DownPayment;

        if(downPayment > _gameManager.CurrentMoney)
        {
            return false;
        }
        else
        {
            return true;
        }
    }
}
