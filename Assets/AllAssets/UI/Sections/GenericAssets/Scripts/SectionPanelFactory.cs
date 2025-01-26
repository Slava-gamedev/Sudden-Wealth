using UnityEngine;
using Zenject;


public interface ISectionPanelFactory
{
    public IEmailSectionController CreateEmailSection(Transform parent);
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
        GameObject prefab = _templateProvider.GetTemplatePrefab(TemplateType.SectionPanel);
        GameObject spawnedSection = GameObject.Instantiate(prefab,parent);
        EmailSectionModel model = new EmailSectionModel();
        ISectionView view = spawnedSection.GetComponent<ISectionView>();
        Sprite sprite = _iconProvider.GetSectionIcon(SectionType.Email);

        view.Init(sprite, "Email");
        
        IEmailSectionController controller = _diContainer.Resolve<IEmailSectionController>();
        controller.Init(view,model);

        return controller;
    }
}
