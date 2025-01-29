using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public interface ISectionPreviewView : IView
{
    public event Action OnExitClick;
    public Transform GetOptionsParent();
    public Transform GetContentParent();
    public void Init(Sprite sprite);
    public void SetMoneyText(string moneyText);
    public void SetTimeText(string timeText);
}

public class SectionPreviewView : MonoBehaviour, ISectionPreviewView
{
    public event Action OnExitClick;
    [SerializeField]
    private Transform _optionsParent;
    [SerializeField]
    private Transform _contentParent;
    [SerializeField]
    private Image _sectionImage;
    [SerializeField]
    private TMP_Text _timeText;
    [SerializeField]
    private TMP_Text _moneyText;
    [SerializeField]
    private Button _exitButton;

    public void Init(Sprite sprite)
    {
        _sectionImage.sprite = sprite;
        _exitButton.onClick.AddListener(OnButtonClick);
    }

    public Transform GetOptionsParent()
    {
        return _optionsParent;
    }

    public Transform GetContentParent()
    {
        return _contentParent;
    }

    public void SetMoneyText(string moneyText)
    {
        _moneyText.text = moneyText;
    }

    public void SetTimeText(string timeText)
    {
        _timeText.text = timeText;
    }

    public void Show()
    {
        gameObject.SetActive(true);
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }

    public void Close()
    {
        Destroy(gameObject);
    }

    private void OnButtonClick()
    {
        OnExitClick?.Invoke();
    }
}
