using UnityEngine;

public interface IDealOptionFactory
{
    public DealOptionView CreateDealOption(Transform parent);
}

public class DealOptionFactory : IDealOptionFactory
{
    private readonly TemplateViewProvider _templateProvider;

    public DealOptionFactory(TemplateViewProvider templateViewProvider)
    {
        _templateProvider = templateViewProvider;
    }

    public DealOptionView CreateDealOption(Transform parent)
    {
        GameObject prefab = _templateProvider.GetTemplatePrefab(TemplateType.DealOption);
        GameObject spawnedGameObject = GameObject.Instantiate(prefab, parent);
        DealOptionView dealOption = spawnedGameObject.GetComponent<DealOptionView>();

        return dealOption;
    }
}
