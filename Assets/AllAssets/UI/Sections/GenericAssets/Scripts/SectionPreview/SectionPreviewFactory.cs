using System;
using UnityEngine;
using Zenject;

public interface ISectionPreviewFactory
{
    public IEmailSectionPreviewController CreateEmailSectionPreview(BaseSectionModel model);
    public IInvestmentsSectionPreviewController CreateInvestmentsSectionPreview(BaseSectionModel model);
}

public class SectionPreviewFactory : ISectionPreviewFactory
{
    private readonly TemplateViewProvider _templateProvider;
    private readonly SectionIconProvider _iconProvider;
    private readonly DiContainer _diContainer;
    private readonly IUIManager _uiManager;
    private readonly IGameManager _gameManager;

    public SectionPreviewFactory(DiContainer diContainer, TemplateViewProvider templateProvider,
        SectionIconProvider iconProvider, IUIManager uIManager, IGameManager gameManager)
    {
        _diContainer = diContainer;
        _templateProvider = templateProvider;
        _iconProvider = iconProvider;
        _uiManager = uIManager;
        _gameManager = gameManager;
    }

    public IEmailSectionPreviewController CreateEmailSectionPreview(BaseSectionModel model)
    {
        IEmailSectionPreviewController controller = CreateSectionPreviewController<IEmailSectionPreviewController>(model, SectionType.Email);
        return controller;
    }

    public IInvestmentsSectionPreviewController CreateInvestmentsSectionPreview(BaseSectionModel model)
    {

        IInvestmentsSectionPreviewController controller = CreateSectionPreviewController<IInvestmentsSectionPreviewController>(model, SectionType.Investments);
        return controller;
    }

    private TPreviewController CreateSectionPreviewController<TPreviewController>(BaseSectionModel model, SectionType type) where TPreviewController : IBaseSectionPreviwController
    {
        GameObject prefab = _templateProvider.GetTemplatePrefab(TemplateType.SectionPreview);
        GameObject spawnedSectionPreview = GameObject.Instantiate(prefab, _uiManager.CanvasTransform);
        ISectionPreviewView view = spawnedSectionPreview.GetComponent<ISectionPreviewView>();

        view = SetupView(view, type);

        _uiManager.OpenNewView(view);

        TPreviewController controller = _diContainer.Resolve<TPreviewController>();
        controller.Init(view, model);
        return controller;
    }

    private ISectionPreviewView SetupView(ISectionPreviewView view, SectionType type)
    {
        Sprite sprite = _iconProvider.GetSectionIcon(type);

        TimeSpan timer = _gameManager.GameTimer.LeftoverTime;
        string formattedTime = string.Format("{0:D2}:{1:D2}", timer.Minutes, timer.Seconds);
        view.Init(sprite);
        view.SetMoneyText(_gameManager.CurrentMoney.ToString() + "$");
        view.SetTimeText(formattedTime);

        return view;
    }
}
