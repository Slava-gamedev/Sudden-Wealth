using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DealOptionView : MonoBehaviour
{
    public event Action<Deal, DealOptionView> OnClick;
    private readonly Color32 wasReadColor = new Color32(255, 255, 255, 100);
    [SerializeField]
    private Button _button;
    [SerializeField]
    private TMP_Text _titleText;
    [SerializeField]
    private TMP_Text _shortDescriptionText;

    private Deal _deal;

    public void Init(Deal deal)
    {
        _deal = deal;

        if (deal.WasRead)
        {
            SetReadTextColor();
        }

        _button.onClick.AddListener(OnButtonClick);
    }

    public void SetTitle(string title)
    {
        _titleText.text = title;
    }

    public void SetShortDescription(string shortDescription)
    {
        _shortDescriptionText.text = shortDescription;
    }

    public void SetReadTextColor()
    {
        _titleText.color = wasReadColor;
        _shortDescriptionText.color = wasReadColor;
    }

    private void OnButtonClick()
    {
        OnClick?.Invoke(_deal, this);
    }


}
