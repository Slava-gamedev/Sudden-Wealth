using UnityEngine;
using Zenject;

public class Starter : MonoBehaviour
{
    [SerializeField]
    private Transform _canvasTransform;
    [SerializeField]
    private Transform _container;
    private ISectionPanelFactory _sectionFactory;
    private IStatsPanelFactory _statsPanelFactory;
    private IUIManager _uiManager;
    private IGameManager _gameManager;

    [Inject]
    private void Construct(ISectionPanelFactory sectionPanelFactory,
        IUIManager uiManager, IGameManager gameManager,
        IStatsPanelFactory statsPanelFactory)
    {
        _sectionFactory = sectionPanelFactory;
        _uiManager = uiManager;
        _gameManager = gameManager;
        _statsPanelFactory = statsPanelFactory;
    }

    void Start()
    {
        Init();
    }

    private void Init()
    {
        _uiManager.Init(_canvasTransform);
        _gameManager.Init();
        _statsPanelFactory.CreateStatsPanel(_canvasTransform);
        _sectionFactory.CreateEmailSection(_container);
    }
    
}
