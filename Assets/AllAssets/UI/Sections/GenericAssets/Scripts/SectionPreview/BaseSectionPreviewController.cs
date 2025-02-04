using System.Collections.Generic;
using UnityEngine;

public interface IBaseSectionPreviewController
{
    public void Init(ISectionPreviewView view, BaseSectionModel model);
}

public abstract class BaseSectionPreviewController<TModel> : IBaseSectionPreviewController
    where TModel : BaseSectionModel
{
    protected readonly IDealOptionFactory _dealOptionFactory;
    protected readonly ISectionContentFactory _contentFactory;
    protected readonly IUIManager _uiManager;
    protected readonly IGameManager _gameManager;

    protected ISectionPreviewView _view;
    protected TModel _model;
    protected List<DealOptionView> _dealOptions;

    public BaseSectionPreviewController(IUIManager uIManager, ISectionContentFactory contentFactory,
        IDealOptionFactory dealOptionFactory, IGameManager gameManager)
    {
        _uiManager = uIManager;
        _contentFactory = contentFactory;
        _dealOptionFactory = dealOptionFactory;
        _gameManager = gameManager;
    }

    public void Init(ISectionPreviewView view, BaseSectionModel model)
    {
        _view = view;
        _model = (TModel)model;

        _dealOptions = new List<DealOptionView>();
        CreateDealOptions();
        SubscribeToEvents();
    }

    protected abstract void Release();
    protected abstract void OpenContent(Deal deal, DealOptionView optionView);

    protected virtual void UnsubscribeFromContentEvents()
    {

    }

    protected virtual void SubscribeToContentEvents()
    {

    }

    protected virtual void SubscribeToEvents()
    {
        _view.OnExitClick += OnExitButtonClick;

        _gameManager.GameTimer.OnTimeChanged += UpdateTimePreviewText;
        _gameManager.OnMoneyChange += UpdateMoneyPreviewText;
    }

    protected virtual void UnsubscribeFromEvents()
    {
        for (int i = 0; i < _dealOptions.Count; i++)
        {
            _dealOptions[i].OnClick -= OpenContent;
        }
        _view.OnExitClick -= OnExitButtonClick;
        _gameManager.GameTimer.OnTimeChanged -= UpdateTimePreviewText;
        _gameManager.OnMoneyChange -= UpdateMoneyPreviewText;
    }

    protected void AddDealOption(Deal deal)
    {
        Transform optionsParent = _view.GetOptionsParent();

        DealOptionView optionView = _dealOptionFactory.CreateDealOption(optionsParent);
        optionView.Init(deal);
        optionView.SetTitle(deal.TextInfo.DealTitle);
        optionView.SetShortDescription(deal.TextInfo.ShortDescription);
        optionView.OnClick += OpenContent;
        _dealOptions.Add(optionView);
    }

    protected void CreateDealOptions()
    {
        foreach (Deal deal in _model.Deals)
        {
            AddDealOption(deal);
        }
    }

    protected void OnExitButtonClick()
    {
        Release();
        _uiManager.CloseCurrentView();
    }

    protected void UpdateTimePreviewText(int minutes, int seconds)
    {
        string formattedTime = string.Format("{0:D2}:{1:D2}", minutes, seconds);
        _view.SetTimeText(formattedTime);
    }

    protected void UpdateMoneyPreviewText(int money)
    {
        string formattedMoney = money + "$";
        _view.SetMoneyText(formattedMoney);
    }

    protected void MarkDealAsRead(Deal deal, DealOptionView optionView)
    {
        if (!deal.WasRead)
        {
            optionView.SetReadTextColor();
            deal.WasRead = true;
            _model.RemoveNotification();
        }
    }
}
