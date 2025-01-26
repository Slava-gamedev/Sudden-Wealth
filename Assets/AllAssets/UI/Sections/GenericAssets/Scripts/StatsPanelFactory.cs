using UnityEngine;
using Zenject;

public interface IStatsPanelFactory
{
    public IStatsPanelController CreateStatsPanel(Transform parent);
}

public class StatsPanelFactory : IStatsPanelFactory
{
    private readonly TemplateViewProvider _templateProvider;
    private readonly DiContainer _diContainer;
    private readonly IUIManager _uiManager;
    private readonly IGameManager _gameManager;

    public StatsPanelFactory(DiContainer diContainer, TemplateViewProvider templateProvider,
        IUIManager uIManager, IGameManager gameManager)
    {
        _diContainer = diContainer;
        _templateProvider = templateProvider;
        _uiManager = uIManager;
        _gameManager = gameManager;
    }

    public IStatsPanelController CreateStatsPanel(Transform parent)
    {
        GameObject prefab = _templateProvider.GetTemplatePrefab(TemplateType.StatsWindow);
        GameObject spawnedStats = GameObject.Instantiate(prefab, parent);
        IStatsView view = spawnedStats.GetComponent<IStatsView>();

        IStatsPanelController controller = _diContainer.Resolve<IStatsPanelController>();
        controller.Init(view);

        return controller;
    }
}
