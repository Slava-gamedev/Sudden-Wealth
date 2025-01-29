using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public interface ISectionView
{
    public event Action OnClick;
    public RedDotNotification GetRedDotNotification();
    public void Init(Sprite sprite, string sectionName);
}

public class SectionView : MonoBehaviour, ISectionView
{
    public event Action OnClick;
    [SerializeField]
    private RedDotNotification _redDotNotification;
    [SerializeField]
    private Button _sectionButton;
    [SerializeField]
    private Image _image;
    [SerializeField]
    private TMP_Text _sectionName;

    public void Init(Sprite sprite, string sectionName)
    {
        _image.sprite = sprite;
        _sectionName.text = sectionName;
        _sectionButton.onClick.AddListener(OnButtonClick);
    }

    public RedDotNotification GetRedDotNotification()
    {
        return _redDotNotification;
    }

    private void OnButtonClick()
    {
        OnClick?.Invoke();
    }

}
