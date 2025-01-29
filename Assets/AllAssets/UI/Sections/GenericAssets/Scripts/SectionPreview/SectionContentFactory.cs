using UnityEngine;

public interface ISectionContentFactory
{
    public EmailContent CreateEmailContent(Transform parent);
    public InvestmentsContent CreateInvestmentsContent(Transform parent);
}

public class SectionContentFactory : ISectionContentFactory
{
    private readonly SectionContentTemplateProvider _contentTemplateProvider;

    public SectionContentFactory(SectionContentTemplateProvider contentTemplateProvider)
    {
        _contentTemplateProvider = contentTemplateProvider;
    }

    public EmailContent CreateEmailContent(Transform parent)
    {
        EmailContent emailContent = CreateContent<EmailContent>(parent, SectionType.Email);
        return emailContent;
    }

    public InvestmentsContent CreateInvestmentsContent(Transform parent)
    {
        InvestmentsContent investmentsContent = CreateContent<InvestmentsContent>(parent, SectionType.Investments);
        return investmentsContent;
    }

    public TContent CreateContent<TContent>(Transform parent, SectionType type) where TContent : IContent
    {
        GameObject prefab = _contentTemplateProvider.GetSectionContentTemplate(type);
        GameObject spawnedGameObject = GameObject.Instantiate(prefab, parent);
        TContent content = spawnedGameObject.GetComponent<TContent>();
        content.Init();

        return content;
    }
}
