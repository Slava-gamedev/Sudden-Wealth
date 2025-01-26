using UnityEngine;

public interface ISectionContentFactory
{
    public EmailContent CreateEmailContent(Transform parent);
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
        GameObject prefab = _contentTemplateProvider.GetSectionContentTemplate(SectionType.Email);
        GameObject spawnedGameObject = GameObject.Instantiate(prefab,parent);
        EmailContent emailContent = spawnedGameObject.GetComponent<EmailContent>();
        emailContent.Init();

        return emailContent;
    }
}
