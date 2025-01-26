using UnityEngine;

public interface IStatsPanelController
{
    public void Init(IStatsView view);
}
public class StatsPanelController : IStatsPanelController
{
    private readonly IGameManager _gameManager;

    private IStatsView _statsView;
    public StatsPanelController(IGameManager gameManager)
    {
        _gameManager = gameManager;
    }

    public void Init(IStatsView view)
    {
        _statsView = view;
        _gameManager.OnMoneyChange += UpdateMoneyText;
        _gameManager.GameTimer.OnTimeChanged += UpdateTimeText;
    }

    public void UpdateMoneyText(int currentMoney)
    {
        string moneyText = currentMoney.ToString() +"$/" + _gameManager.MoneyGoal + "$";
        _statsView.SetMoneyText(moneyText);
    }

    public void UpdateTimeText(int minutes, int seconds)
    {
        string timeText = string.Format("{0:D2}:{1:D2}", minutes, seconds);
        _statsView.SetMoneyText(timeText);
    }
}
