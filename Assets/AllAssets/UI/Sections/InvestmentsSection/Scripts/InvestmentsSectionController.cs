using UnityEngine;

public interface IInvestmentsSectionController : ISectionController
{
    public void TransferDeal(Deal deal);
}

public class InvestmentsSectionController : IInvestmentsSectionController
{
    private readonly ISectionPreviewFactory _sectionPreviewFactory;

    private ISectionView _view;
    private BaseSectionModel _model;

    public InvestmentsSectionController(ISectionPreviewFactory sectionPreviewFactory)
    {
        _sectionPreviewFactory = sectionPreviewFactory;
    }

    public void Init(ISectionView view, BaseSectionModel model)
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
        Debug.Log($"notifications before transfer: {_model.NotificationCount}");
        _model.AddDeal(deal);
        Debug.Log($"notifications after transfer: {_model.NotificationCount}");

    }
}
