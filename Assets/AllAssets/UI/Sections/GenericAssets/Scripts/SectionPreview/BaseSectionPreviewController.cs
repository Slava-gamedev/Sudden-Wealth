using System.Collections.Generic;
using UnityEngine;

public interface IBaseSectionPreviwController
{
    public void Init(ISectionPreviewView view, BaseSectionModel model);
}

public abstract class BaseSectionPreviewController : IBaseSectionPreviwController
{
    protected readonly IDealOptionFactory _dealOptionFactory;
    protected readonly ISectionContentFactory _contentFactory;
    protected readonly IUIManager _uiManager;
    protected readonly IGameManager _gameManager;

    protected ISectionPreviewView _view;
    protected BaseSectionModel _model;
    protected List<DealOptionView> _dealOptions;

    public BaseSectionPreviewController(IUIManager uIManager, ISectionContentFactory contentFactory,
        IDealOptionFactory dealOptionFactory, IGameManager gameManager)
    {
        _uiManager = uIManager;
        _contentFactory = contentFactory;
        _dealOptionFactory = dealOptionFactory;
        _gameManager = gameManager;
    }

    public virtual void Init(ISectionPreviewView view, BaseSectionModel model)
    {
        _view = view;
        _model = model;

        _dealOptions = new List<DealOptionView>();
        CreateDealOptions();
        SubscribeToEvents();
    }

    protected abstract void Release();
    protected abstract void OpenContent(Deal deal, DealOptionView optionView);


    protected virtual void SubscribeToEvents()
    {
        _view.OnExitClick += OnExitButtonClick;

        _gameManager.GameTimer.OnTimeChanged += UpdateTimePreviewText;
    }

    protected virtual void UnsubscribeFromEvents()
    {
        for (int i = 0; i < _dealOptions.Count; i++)
        {
            _dealOptions[i].OnClick -= OpenContent;
        }
        _view.OnExitClick -= OnExitButtonClick;
        _gameManager.GameTimer.OnTimeChanged -= UpdateTimePreviewText;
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
        List<Deal> availableDeals = _model.Deals;

        for (int i = 0; i < availableDeals.Count; i++)
        {
            AddDealOption(availableDeals[i]);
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
