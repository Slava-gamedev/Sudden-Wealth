using TMPro;
using UnityEngine;

public class HiringContent : MonoBehaviour
{
    [SerializeField]
    private TMP_Text _titleText;
    [SerializeField]
    private TMP_Text _responseText;
    [SerializeField]
    private TMP_Text _authorText;
    [SerializeField]
    private TMP_Text _downpaymentText;
    [SerializeField]
    private TMP_Text _expectedProfitText;
    [SerializeField]
    private TMP_Text _remainingTimeText;

    public void SetDownpaymentText(string downpayment)
    {
        _downpaymentText.text = downpayment;
    }

    public void SetExpectedProfitText(string expectedProfit)
    {
        _expectedProfitText.text = expectedProfit;
    }

    public void SetRemainingTimeText(string remainingTime)
    {
        _remainingTimeText.text = remainingTime;
    }

    public void SetTitleText(string title)
    {
        _titleText.text = title;
    }

    public void SetResponseText(string response)
    {
        _responseText.text = response;
    }

    public void SetAuthorText(string author)
    {
        _authorText.text = author;
    }
}
