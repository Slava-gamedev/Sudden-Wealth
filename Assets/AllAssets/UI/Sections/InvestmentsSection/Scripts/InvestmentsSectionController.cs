using System;

public interface IInvestmentsSectionController : ISectionController<InvestmentsSectionModel>
{
    public void TransferDeal(Deal deal);
    public void StopTimers();
}

public class InvestmentsSectionController : IInvestmentsSectionController
{
    private readonly ISectionPreviewFactory _sectionPreviewFactory;

    private ISectionView _view;
    private InvestmentsSectionModel _model;

    public InvestmentsSectionController(ISectionPreviewFactory sectionPreviewFactory)
    {
        _sectionPreviewFactory = sectionPreviewFactory;
    }

    public void Init(ISectionView view, InvestmentsSectionModel model)
    {
        _view = view;
        _model = model;
        RedDotNotification redDotNotification = _view.GetRedDotNotification();

        _model.OnNotificationCountChanged += redDotNotification.SetNotifications;
        _view.OnClick += OnButtonClick;
    }

    public void OnButtonClick()
    {
        IInvestmentsSectionPreviewController emailPreview = _sectionPreviewFactory.CreateInvestmentsSectionPreview(_model);
    }

    public void TransferDeal(Deal deal)
    {
        _model.AddDeal(deal);
    }

    public void StopTimers()
    {
        _model.StopAllTimers();
    }
}
