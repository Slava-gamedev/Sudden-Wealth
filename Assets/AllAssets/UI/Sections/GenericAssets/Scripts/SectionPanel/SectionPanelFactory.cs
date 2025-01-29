using UnityEngine;
using Zenject;


public interface ISectionPanelFactory
{
    public IEmailSectionController CreateEmailSection(Transform parent);
    public IInvestmentsSectionController CreateInvestmentsSection(Transform parent);
}

public class SectionPanelFactory : ISectionPanelFactory
{
    private TemplateViewProvider _templateProvider;
    private SectionIconProvider _iconProvider;
    private DiContainer _diContainer;

    public SectionPanelFactory(DiContainer diContainer, TemplateViewProvider templateProvider,
        SectionIconProvider iconProvider)
    {
        _diContainer = diContainer;
        _templateProvider = templateProvider;
        _iconProvider = iconProvider;
    }

    public IEmailSectionController CreateEmailSection(Transform parent)
    {
        IEmailSectionController controller = CreateSection<IEmailSectionController>(parent, SectionType.Email, "Email");
        return controller;
    }

    public IInvestmentsSectionController CreateInvestmentsSection(Transform parent)
    {
        IInvestmentsSectionController controller = CreateSection<IInvestmentsSectionController>(parent, SectionType.Investments, "Investments");
        return controller;
    }

    private TSectionController CreateSection<TSectionController>(Transform parent, SectionType type, string sectionName) where TSectionController : ISectionController
    {
        GameObject prefab = _templateProvider.GetTemplatePrefab(TemplateType.SectionPanel);
        GameObject spawnedSection = GameObject.Instantiate(prefab, parent);
        EmailSectionModel model = new EmailSectionModel();
        ISectionView view = spawnedSection.GetComponent<ISectionView>();
        Sprite sprite = _iconProvider.GetSectionIcon(type);

        view.Init(sprite, sectionName);

        TSectionController controller = _diContainer.Resolve<TSectionController>();
        controller.Init(view, model);

        return controller;
    }
}
