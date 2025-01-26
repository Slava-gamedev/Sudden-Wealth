using System.Collections.Generic;
using UnityEngine;

public interface IUIManager
{
    public void Init(Transform canvasTransform);
    public Transform CanvasTransform { get; }
    public void OpenNewView(IView panel);
    public void CloseCurrentView();
}

public class UIManager : IUIManager
{
    private Stack<IView> _uiStack;
    public Transform CanvasTransform { get; private set; }
    
    public void Init(Transform canvasTransform)
    {
        _uiStack = new Stack<IView>();
        CanvasTransform = canvasTransform;
    }

    public void OpenNewView(IView panel)
    {
        IView previousPanel = (_uiStack != null && _uiStack.Count > 0) ? _uiStack.Peek() : null;
        previousPanel?.Hide();

        _uiStack.Push(panel);
        panel.Show();
    }

    public void CloseCurrentView()
    {
        IView currentPanel = _uiStack.Pop();
        currentPanel.Close();
        if(_uiStack.TryPeek(out IView previousPanel))
        {
            previousPanel.Show();
        }
    }
}
