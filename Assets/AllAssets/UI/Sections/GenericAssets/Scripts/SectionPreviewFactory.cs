using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.U2D;
using Zenject;

public interface ISectionPreviewFactory
{
    public IEmailSectionPreviewController CreateEmailSectionPreview(BaseSectionModel model);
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
        GameObject prefab = _templateProvider.GetTemplatePrefab(TemplateType.SectionPreview);
        GameObject spawnedSectionPreview = GameObject.Instantiate(prefab, _uiManager.CanvasTransform);
        ISectionPreviewView view = spawnedSectionPreview.GetComponent<ISectionPreviewView>();

        view = SetupView(view, SectionType.Email);

        _uiManager.OpenNewView(view);

        IEmailSectionPreviewController controller = _diContainer.Resolve<IEmailSectionPreviewController>();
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
