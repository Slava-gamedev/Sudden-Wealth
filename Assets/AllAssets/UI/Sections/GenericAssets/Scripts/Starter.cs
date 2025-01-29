using UnityEngine;
using Zenject;

public class Starter : MonoBehaviour
{
    [SerializeField]
    private Transform _canvasTransform;
    [SerializeField]
    private Transform _container;
    private IStatsPanelFactory _statsPanelFactory;
    private IUIManager _uiManager;
    private IGameManager _gameManager;
    private ISectionManager _sectionManager;

    [Inject]
    private void Construct(IUIManager uiManager, IGameManager gameManager,
        IStatsPanelFactory statsPanelFactory, ISectionManager sectionManager)
    {
        _uiManager = uiManager;
        _gameManager = gameManager;
        _statsPanelFactory = statsPanelFactory;
        _sectionManager = sectionManager;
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
        _sectionManager.Init(_container);
    }
    
}
