using UnityEngine;

public interface IHiringSectionController
{
    public void Init(ISectionView view, HiringSectionModel model);
}
public class HiringSectionController : IHiringSectionController
{
    private readonly ISectionPreviewFactory _sectionPreviewFactory;

    private ISectionView _view;
    private BaseSectionModel _model;

    public HiringSectionController(ISectionPreviewFactory sectionPreviewFactory)
    {
        _sectionPreviewFactory = sectionPreviewFactory;
    }

    public void Init(ISectionView view, HiringSectionModel model)
    {
        _view = view;
        _model = model;
        RedDotNotification redDotNotification = _view.GetRedDotNotification();

        _model.OnNotificationCountChanged += redDotNotification.SetNotifications;
        _view.OnClick += OnButtonClick;

    }

    public void OnButtonClick()
    {
        IEmailSectionPreviewController emailPreview = _sectionPreviewFactory.CreateEmailSectionPreview(_model);
    }
}
