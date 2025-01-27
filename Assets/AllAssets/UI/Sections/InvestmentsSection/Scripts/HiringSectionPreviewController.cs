using System.Collections.Generic;
using UnityEngine;

public interface IHiringSectionPreviewController : IBaseSectionPreviwController
{
}

public class HiringSectionPreviewController : BaseSectionPreviewController, IHiringSectionPreviewController
{
    public HiringSectionPreviewController(IUIManager uIManager, ISectionContentFactory contentFactory,
        IDealOptionFactory dealOptionFactory, IGameManager gameManager) 
        : base(uIManager, contentFactory, dealOptionFactory, gameManager)
    {
    }

    public void Init(ISectionPreviewView view, EmailSectionModel model)
    {
        _view = view;
        _model = model;

        _dealOptions = new List<DealOptionView>();
        CreateDealOptions();
        SubscribeToEvents();
    }

    protected override void OpenContent(Deal deal, DealOptionView optionView)
    {
        throw new System.NotImplementedException();
    }

    protected override void Release()
    {
        throw new System.NotImplementedException();
    }
}
