using TMPro;
using UnityEngine;

public interface IStatsView
{
    public void SetMoneyText(string moneyText);
    public void SetTimerText(string timeText);
}

public class StatsView : MonoBehaviour, IStatsView
{
    [SerializeField]
    private TMP_Text _timeText;
    [SerializeField]
    private TMP_Text _moneyText;

    public void SetMoneyText(string moneyText)
    {
        _moneyText.text = moneyText;
    }

    public void SetTimerText(string timeText)
    {
        _timeText.text = timeText;
    }
}
