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
        return CreateSection<IEmailSectionController, EmailSectionModel>(parent, SectionType.Email, "Email");
    }

    public IInvestmentsSectionController CreateInvestmentsSection(Transform parent)
    {
        return CreateSection<IInvestmentsSectionController, InvestmentsSectionModel>(parent, SectionType.Investments, "Investments");
    }

    private TSectionController CreateSection<TSectionController, TModel>(Transform parent, SectionType type, string sectionName)
        where TModel : BaseSectionModel
        where TSectionController : ISectionController<TModel>
    {
        GameObject prefab = _templateProvider.GetTemplatePrefab(TemplateType.SectionPanel);
        GameObject spawnedSection = GameObject.Instantiate(prefab, parent);
        TModel model = _diContainer.Resolve<TModel>();
        ISectionView view = spawnedSection.GetComponent<ISectionView>();
        Sprite sprite = _iconProvider.GetSectionIcon(type);

        view.Init(sprite, sectionName);

        TSectionController controller = _diContainer.Resolve<TSectionController>();
        controller.Init(view, model);

        return controller;
    }
}
