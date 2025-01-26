using System.Collections.Generic;
using UnityEngine;

public interface IEmailSectionPreviewController
{
    public void Init(ISectionPreviewView view, EmailSectionModel model);
    public void AddDealOption(Deal deal);
}

public class EmailSectionPreviewController : IEmailSectionPreviewController
{
    private readonly IDealOptionFactory _dealOptionFactory;
    private readonly IUIManager _uiManager;
    private readonly ISectionContentFactory _contentFactory;
    private readonly IGameManager _gameManager;
    private ISectionPreviewView _view;
    private EmailSectionModel _model;
    private List<DealOptionView> _dealOptions;
    private EmailContent _currentContent;

    public EmailSectionPreviewController(IUIManager uIManager, ISectionContentFactory contentFactory,
        IDealOptionFactory dealOptionFactory, IGameManager gameManager)
    {
        _uiManager = uIManager;
        _contentFactory = contentFactory;
        _dealOptionFactory = dealOptionFactory;
        _gameManager = gameManager;
    }

    public void Init(ISectionPreviewView view, EmailSectionModel model)
    {
        _view = view;
        _model = model;

        _dealOptions = new List<DealOptionView>();
        CreateDealOptions();
        SubscribeToEvents();
    }

    public void AddDealOption(Deal deal)
    {
        Transform optionsParent = _view.GetOptionsParent();

        DealOptionView optionView = _dealOptionFactory.CreateDealOption(optionsParent);
        optionView.Init(deal);
        optionView.SetTitle(deal.TextInfo.DealTitle);
        optionView.SetShortDescription(deal.TextInfo.ShortDescription);
        _dealOptions.Add(optionView);
    }

    private void CreateDealOptions()
    {
        List<Deal> availableDeals = _model.AvailableDeals;

        for (int i = 0; i < availableDeals.Count; i++)
        {
            AddDealOption(availableDeals[i]);
        }
    }

    private void OpenContent(Deal deal, DealOptionView optionView)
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

        _currentContent.OnAccept += OnAcceptedDeal;
        _currentContent.OnDecline += OnDeclinedDeal;
    }

    private void CloseContent()
    {
        if(_currentContent != null)
        {
            _currentContent.OnAccept -= OnAcceptedDeal;
            _currentContent.OnAccept -= OnAcceptedDeal;
        }
    }

    private void SubscribeToEvents()
    {
        for (int i = 0; i < _dealOptions.Count; i++)
        {
            _dealOptions[i].OnClick += OpenContent;
        }
        _view.OnExitClick += OnExitButtonClick;

        _gameManager.GameTimer.OnTimeChanged += UpdateTimeText;
    }

    private void UnsubscribeFromEvents()
    {
        for (int i = 0; i < _dealOptions.Count; i++)
        {
            _dealOptions[i].OnClick -= OpenContent;
        }
        _view.OnExitClick -= OnExitButtonClick;
        _gameManager.GameTimer.OnTimeChanged -= UpdateTimeText;
    }

    private void OnExitButtonClick()
    {
        Release();
        _uiManager.CloseCurrentView();
    }

    private void OnAcceptedDeal()
    {
        Debug.Log("accepted the deal");
    }
    private void OnDeclinedDeal()
    {
        Debug.Log("declined the deal");
    }

    private void Release()
    {
        CloseContent();
        UnsubscribeFromEvents();
    }

    private void UpdateTimeText(int minutes, int seconds)
    {
        string formattedTime = string.Format("{0:D2}:{1:D2}", minutes, seconds);
        _view.SetTimeText(formattedTime);
    }

    private void MarkDealAsRead(Deal deal, DealOptionView optionView)
    {
        if (!deal.WasRead)
        {
            optionView.SetReadTextColor();
            deal.WasRead = true;
            _model.RemoveNotification();
        }
    }
}
