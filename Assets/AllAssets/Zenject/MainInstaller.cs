using Zenject;
using UnityEngine;
public class MainInstaller : MonoInstaller
{
    [SerializeField]
    private TemplateViewProvider _templateViewProvider;
    [SerializeField]
    private SectionIconProvider _sectionIconProvider;
    [SerializeField]
    private DealProvider _dealProvider;
    [SerializeField]
    private SectionContentTemplateProvider _sectionContentProvider;

    public override void InstallBindings()
    {
        BindProviders();
        BindControllers();
        BindManagers();
        BindFactories();
        BindGenerators();
        BindModels();
    }

    #region BindMethods
    private void BindFactories()
    {
        Container.Bind<ISectionPanelFactory>().To<SectionPanelFactory>().AsSingle();
        Container.Bind<ISectionPreviewFactory>().To<SectionPreviewFactory>().AsSingle();
        Container.Bind<ISectionContentFactory>().To<SectionContentFactory>().AsSingle();
        Container.Bind<IDealOptionFactory>().To<DealOptionFactory>().AsSingle();
        Container.Bind<IStatsPanelFactory>().To<StatsPanelFactory>().AsSingle();
    }

    private void BindProviders()
    {
        Container.Bind<TemplateViewProvider>().FromInstance(_templateViewProvider).AsSingle();
        Container.Bind<SectionIconProvider>().FromInstance(_sectionIconProvider).AsSingle();
        Container.Bind<DealProvider>().FromInstance(_dealProvider).AsSingle();
        Container.Bind<SectionContentTemplateProvider>().FromInstance(_sectionContentProvider).AsSingle();
    }

    private void BindControllers()
    {
        Container.Bind<IStatsPanelController>().To<StatsPanelController>().AsTransient();
        Container.Bind<IEmailSectionController>().To<EmailSectionController>().AsTransient();
        Container.Bind<IEmailSectionPreviewController>().To<EmailSectionPreviewController>().AsTransient();
        Container.Bind<IInvestmentsSectionController>().To<InvestmentsSectionController>().AsTransient();
        Container.Bind<IInvestmentsSectionPreviewController>().To<InvestmentsSectionPreviewController>().AsTransient();

    }

    private void BindManagers()
    {
        Container.Bind<IUIManager>().To<UIManager>().AsSingle();
        Container.Bind<IGameManager>().To<GameManager>().AsSingle();
        Container.Bind<ISectionManager>().To<SectionManager>().AsSingle();
    }

    private void BindGenerators()
    {
        Container.Bind<IDealGenerator>().To<DealGenerator>().AsSingle();

    }

    private void BindModels()
    {
        Container.Bind<EmailSectionModel>().To<EmailSectionModel>().AsTransient();
        Container.Bind<InvestmentsSectionModel>().To<InvestmentsSectionModel>().AsTransient();

    }
    #endregion
}
