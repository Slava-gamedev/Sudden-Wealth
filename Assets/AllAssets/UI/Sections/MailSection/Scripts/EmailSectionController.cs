public interface IEmailSectionController
{
    public void Init(ISectionView view, EmailSectionModel model);
}

public class EmailSectionController : IEmailSectionController
{
    private readonly ISectionPreviewFactory _sectionPreviewFactory;
    private readonly IDealGenerator _dealGenerator;

    private ISectionView _view;
    private EmailSectionModel _model;

    public EmailSectionController(ISectionPreviewFactory sectionPreviewFactory,
        IDealGenerator dealGenerator)
    {
        _sectionPreviewFactory = sectionPreviewFactory;
        _dealGenerator = dealGenerator;
    }

    public void Init(ISectionView view, EmailSectionModel model)
    {
        _view = view;
        _model = model;

        RedDotNotification redDotNotification = _view.GetRedDotNotification();

        _dealGenerator.Init();
        _model.OnNotificationCountChanged += redDotNotification.SetNotifications;
        _dealGenerator.OnDealGenerated += _model.AddDeal;
        _view.OnClick += OnButtonClick;

        _dealGenerator.StartGeneratingDeals();
    }

    public void OnButtonClick()
    {
        IEmailSectionPreviewController emailPreview = _sectionPreviewFactory.CreateEmailSectionPreview(_model);
        _dealGenerator.OnDealGenerated -= emailPreview.AddDealOption;
        _dealGenerator.OnDealGenerated += emailPreview.AddDealOption;
    }
}
