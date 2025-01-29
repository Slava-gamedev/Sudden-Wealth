using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EmailContent : MonoBehaviour, IContent
{
    public event Action OnAccept;
    public event Action OnDecline;

    [SerializeField]
    private TMP_Text _titleText;
    [SerializeField]
    private TMP_Text _descriptionText;
    [SerializeField]
    private TMP_Text _authorText;
    [SerializeField]
    private TMP_Text _downpaymentText;
    [SerializeField]
    private TMP_Text _profitPercentageText;
    [SerializeField]
    private TMP_Text _timeTillProfitText;
    [SerializeField]
    private Button _acceptButton;
    [SerializeField]
    private Button _declineButton;

    public void Init()
    {
        _acceptButton.onClick.AddListener(OnAcceptButtonClick);
        _declineButton.onClick.AddListener(OnDeclineButtonClick);
    }

    public void DestroyItself()
    {
        Destroy(gameObject);
    }

    public void SetDownpayment(string downpayment)
    {
        _downpaymentText.text = downpayment;
    }

    public void SetProfitPercentage(string profitPercentage)
    {
        _profitPercentageText.text = profitPercentage;
    }

    public void SetTimeTillProfitText(string profitPercentage)
    {
        _timeTillProfitText.text = profitPercentage;
    }

    public void SetTitle(string title)
    {
        _titleText.text = title;
    }

    public void SetDescription(string description)
    {
        _descriptionText.text = description;
    }

    public void SetAuthorText(string author)
    {
        _authorText.text = author;
    }

    private void OnAcceptButtonClick()
    {
        OnAccept?.Invoke();
    }

    private void OnDeclineButtonClick()
    {
        OnDecline?.Invoke();
    }
}
